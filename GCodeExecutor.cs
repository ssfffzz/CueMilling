using csLTDMC;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System;
using System.Linq;
using 球杆雕铣机;
using System.Windows.Forms;
using Assemble;
using Zazaniao;
using Sunny.UI;
using System.Threading;
using System.Text;
using static System.Windows.Forms.LinkLabel;

public class GCodeExecutor//Executor执行
{
    private ushort MyCardNo;//卡号
    private ushort MyCrd;//坐标系号
    private ushort MyaxisNum;//轴数
    private ushort[] axes;//轴数组
    private ushort positionMode;//位置模式

    int line = 0;//运行行数

    // 1.定义一个事件，用于传递运行信息(界面)
    public event EventHandler<string> OnStatusUpdate;

    // 2.触发事件的方法
    protected virtual void RaiseStatusUpdate(string message)
    {
        OnStatusUpdate?.Invoke(this, message);
    }





    public GCodeExecutor(ushort cardNo, ushort crd, ushort axisNum, ushort[] axisArray, ushort mode)
    {
        MyCardNo = cardNo;
        MyCrd = crd;
        MyaxisNum = axisNum;
        axes = axisArray;
        positionMode = mode;
    }

    public async Task ExecuteFile(string filePath, CancellationToken token, int startLine)
    {
        if (token.IsCancellationRequested)
        {

            LTDMC.dmc_conti_stop_list(0, 0, 1);
            LTDMC.dmc_emg_stop(0);
            return;
        }
        // 初始化命令列表和上次使用的坐标值和进给速度
        List<MotionCommand> commands = new List<MotionCommand>();
        int lastGCode = -1; // 初始化为-1表示尚未设置

        try
        {
            using (var reader = new StreamReader(filePath))
            {
                double lastX = 0, lastY = 0, lastZ = 0, lastF = 0, lastB = 0, lastA = 0; // 上一次使用的坐标值和进给速度
                int lineCount = 0, M = 0, S = 0;
                line = startLine;
                while (!reader.EndOfStream)
                {
                    // 检查取消令牌是否已请求取消
                    token.ThrowIfCancellationRequested();
                    // 指定轴停止运动
                    await WaitForG1suspend(MyCardNo, 0);

                    string line = await reader.ReadLineAsync();// 读取G代码行
                    if (string.IsNullOrEmpty(line) || line.StartsWith("(")) continue;// 跳过空行或空白行

                    if (line.StartsWith("M"))
                    {
                        ControlSpindle control;
                        try
                        {
                            control = ParseLineTwo(line.Trim());
                        }
                        catch (Exception ex)
                        {
                            LogException(ex, "解析G代码行", line);
                            continue; // 跳过当前行继续处理下一行
                        }
                        if (control.M == 3)
                        {
                            try
                            {
                                int frequency = Convert.ToInt32(Convert.ToDouble(control.S) * (400f / 24000f) * 100f);//更具实际情况修改额定值// * 100f
                                CommunicationEx.RTU_W_INT32(1, 28693, frequency);

                                if (LTDMC.dmc_read_outbit(MyCardNo, 0) == 1)
                                {
                                    LTDMC.dmc_write_outbit(MyCardNo, 0, 0);
                                    LTDMC.dmc_write_outbit(MyCardNo, 2, 0);
                                    FrmMain.plateSpindleAir = true;
                                }

                            }
                            catch (Exception)
                            {

                            }


                        }
                        //if (control.M == 30)
                        //{
                        //    FrmMain.reachSpeed = false;



                        //}
                    }
                    else
                    {

                        MotionCommand command;
                        try
                        {
                            command = ParseLine(line.Trim(), lastX, lastY, lastZ, lastB, lastA, lastF, lastGCode);
                        }
                        catch (Exception ex)
                        {
                            LogException(ex, "解析G代码行", line);
                            continue; // 跳过当前行继续处理下一行
                        }

                        if (command.X.HasValue) lastX = command.X.Value;
                        if (command.Y.HasValue) lastY = command.Y.Value;
                        if (command.Z.HasValue) lastZ = command.Z.Value;
                        if (command.B.HasValue) lastB = command.B.Value;
                        if (command.A.HasValue) lastA = command.A.Value;
                        if (command.FeedRate.HasValue) lastF = command.FeedRate.Value;

                        if (command.GCode == 0 || command.GCode == 1) // 更新最后一次有效的G代码
                        {
                            lastGCode = command.GCode;
                        }
                        lineCount++;// 行计数加1
                                    // 3.触发事件，传递当前行号信息
                                    // 从 startLine 开始执行命令
                        if (lineCount >= startLine)
                        {
                            if (lineCount == startLine)
                            {
                                command.GCode = 0;
                            }

                            commands.Add(command);
                        }

                    }

                    //lineCount++;// 行计数加1

                    // 每1000行或命令列表非空时执行命令
                    //  if (lineCount % 1000 == 0 || commands.Count > 0)
                    if (lineCount >= startLine && lineCount % 1000 == 0 && commands.Count > 0)
                    {

                        await ExecutePendingCommands(commands, MyCardNo, MyCrd, MyaxisNum, axes, positionMode, token);
                    }

                }

                // 确保所有剩余命令被执行
                if (lineCount >= startLine && commands.Count > 0)
                {

                    await ExecutePendingCommands(commands, MyCardNo, MyCrd, MyaxisNum, axes, positionMode, token);
                }
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("指定的G代码文件未找到，请检查文件路径。");
        }
        catch (IOException ex)
        {
            LogException(ex, "读取G代码文件");
        }
        catch (Exception ex)
        {
            LogException(ex, "处理过程中发生未知错误");
        }
        finally
        {

        }

    }

    /// <summary>
    /// `ExecutePendingCommands`方法用于执行待处理的命令，并确保有足够的缓冲区空间。
    /// </summary>
    /// <param name="commands"></param>
    /// <param name="cardNo"></param>
    /// <param name="crd"></param>
    /// <param name="axisNum"></param>
    /// <param name="axes"></param>
    /// <param name="positionMode"></param>
    /// <returns></returns>
    private async Task ExecutePendingCommands(List<MotionCommand> commands, ushort cardNo, ushort crd, ushort axisNum, ushort[] axes, ushort positionMode, CancellationToken token)
    {
        if (token.IsCancellationRequested)
        {

            LTDMC.dmc_conti_stop_list(0, 0, 1);
            LTDMC.dmc_emg_stop(0);
            return;
        }
        ushort[] firstThreeAxes = new ushort[3];
        Array.Copy(axes, firstThreeAxes, 3);



        StringBuilder builder = new StringBuilder();
        foreach (var command in commands)
        {
            // 指定轴暂停运动
            await WaitForG1suspend(MyCardNo, 0);


            // RaiseStatusUpdate($"当前行: {line} {(command.GCode == 1 ? "连续插补" : command.GCode == 0 ? "快速定位" : $"G:{command.GCode}")}");line++;
            RaiseStatusUpdate(line.ToString()); ; line++;

            if (command.GCode == 1) // G1指令
            {
                builder.AppendLine($"{command.X},{command.Y},{command.X}");
                //await EnsureBufferSpace(cardNo, crd); // 确保有足够的缓冲区空间
                // 确保所有G0命令已完成
                

                LoadPositionsToBuffer(new List<double[]> { new double[] { command.X ?? 0, command.Y ?? 0, command.Z ?? 0, command.FeedRate ?? 0 } }, cardNo, crd, axisNum, firstThreeAxes, 1 /* 绝对定位模式 */, token);
            }
            else if (command.GCode == 0) // G0指令
            {
                // 确保所有G1任务已完成
                await WaitForG1Completion(cardNo, 0);

                await ExecuteG0Command(command.X ?? 0, command.Y ?? 0, command.Z ?? 0, command.B ?? 0, command.A ?? 0, cardNo, axes, token);
                await WaitForG0Completion1();
            }
        }
        commands.Clear(); // 清除已执行的命令
        File.WriteAllText("./nc.txt", builder.ToString());
    }

    private const int BUFFER_THRESHOLD = 1024; // 假设需要至少1024个单位的空间，根据实际情况调整
    /// <summary>
    /// `EnsureBufferSpace`方法用于确保有足够的缓冲区空间，以防止缓冲区溢出。
    /// </summary>
    /// <param name="cardNo"></param>
    /// <param name="crd"></param>
    /// <returns></returns>
    private async Task EnsureBufferSpace(ushort cardNo, ushort crd)
    {
        int a = LTDMC.dmc_conti_remain_space(cardNo, crd);
        //查询插补缓冲区剩余插补空间<1024
        while (LTDMC.dmc_conti_remain_space(cardNo, crd) < BUFFER_THRESHOLD)
        // while (10000 < BUFFER_THRESHOLD)
        {
            await Task.Delay(10); // 等待一段时间后重试，避免过于频繁的检查
        }
    }

    private void LogException(Exception ex, string operation, string additionalInfo = "")
    {
        var st = new StackTrace(ex, true);
        var frame = st.GetFrame(0); // 获取第一个帧，即异常发生的地方
        int lineNumber = frame.GetFileLineNumber(); // 获取行号
        string fileName = frame.GetFileName(); // 获取文件名

        Console.WriteLine($"在执行 \"{operation}\" 时发生错误: {ex.Message}\n" +
                          $"详细信息: {additionalInfo}\n" +
                          $"异常发生在文件: {fileName}, 行号: {lineNumber}");
    }
    /// <summary>
    /// 方法用于等待G1指令完成
    /// </summary>
    /// <param name="cardNo"></param>
    /// <param name="crd"></param>
    /// <returns></returns>
    private async Task WaitForG1Completion(ushort cardNo, ushort crd)
    {

        try
        {
            LTDMC.dmc_conti_close_list(0, 0);
            //读取连续插补运动状态， || LTDMC.dmc_conti_get_run_state(cardNo, crd) == 1
            while (LTDMC.dmc_conti_get_run_state(cardNo, crd) == 0 || LTDMC.dmc_conti_get_run_state(cardNo, crd) == 1)
            {
                await Task.Delay(10); // 使用异步延迟代替Thread.Sleep以避免阻塞主线程
            }
            await Task.Delay(10);

            LTDMC.dmc_conti_stop_list(0, 0, 1);
        }
        catch (Exception ex)
        {
            LogException(ex, "等待G1指令完成");
        }
    }
    /// <summary>
    /// 读取指定坐标系的插补运动状态=1为暂停
    /// </summary>
    /// <param name="cardNo"></param>
    /// <param name="crd"></param>
    /// <returns></returns>
    private async Task WaitForG1suspend(ushort cardNo, ushort crd)
    {

        try
        {
            //读取连续插补运动状态LTDMC.dmc_conti_get_run_state(0, 0) == 1
            while (LTDMC.dmc_conti_get_run_state(cardNo, crd) == 1)
            {
                await Task.Delay(100); // 使用异步延迟代替Thread.Sleep以避免阻塞主线程
            }

        }
        catch (Exception ex)
        {
            LogException(ex, "WaitForSuspend");
        }
    }

    private async Task WaitForG0Completion1()
    {

        //while (LTDMC.dmc_check_done(0, 0) == 0)
        //{
        //    await Task.Delay(5); // 使用异步延迟避免阻塞主线程
        //}
        //while (LTDMC.dmc_check_done(0, 1) == 0)
        //{
        //    await Task.Delay(5); // 使用异步延迟避免阻塞主线程
        //}
        while (LTDMC.dmc_check_done(0, 2) == 0)
        {
            await Task.Delay(5); // 使用异步延迟避免阻塞主线程
        }
        //while (LTDMC.dmc_check_done(0, 3) == 0)
        //{
        //    await Task.Delay(5); // 使用异步延迟避免阻塞主线程
        //}
        await Task.Delay(5);

    }
    #region MyRegion
    /// <summary>
    /// `ExecuteG0Command`方法用于执行快速定位命令，这里仅用于演示，实际应用中需要根据硬件控制API进行实现。
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    //private void ExecuteG0Command(double x, double y, double z)
    //{
    //    try
    //    {
    //        Console.WriteLine($"执行快速定位: X{x}, Y{y}, Z{z}");
    //        // 这里需要调用实际的硬件控制API来实现快速定位
    //    }
    //    catch (Exception ex)
    //    {
    //        LogException(ex, "执行G0命令");
    //    }
    //}
    // 日志记录异常
    //private void LogException(Exception ex, string operation, string additionalInfo = "")
    //{
    //    Console.WriteLine($"在执行 \"{operation}\" 时发生错误: {ex.Message}\n" +
    //                      $"详细信息: {additionalInfo}");
    //}
    //private void ExecuteG0Command(double x, double y, double z)
    //{
    //    try
    //    {
    //        // 定义轴编号和对应的目标位置
    //        var axisTargets = new Dictionary<ushort, double>
    //    {
    //        { 2, z }, // Z轴
    //        { 1, y }, // Y轴
    //        { 0, x }  // X轴
    //    };
    //        //WaitForG1Completion
    //        foreach (var axisTarget in axisTargets)
    //        {
    //            ushort axis = axisTarget.Key;
    //            double position = axisTarget.Value;

    //            ushort statemachine = 0;
    //            LTDMC.nmc_get_axis_state_machine(MyCardNo, axis, ref statemachine); // 获取轴状态机

    //            if (statemachine != 4) // 如果轴状态机不等于4，表示轴未准备好
    //            {
    //                Console.WriteLine($"轴 {axis} 未准备好");
    //                continue; // 跳过未准备好的轴
    //            }

    //            // 设置单轴运动速度曲线
    //            LTDMC.dmc_set_profile_unit(0, axis, 200, 5000, 0.01, 0.01, 200);
    //            LTDMC.dmc_set_s_profile(0, axis, 0, 0.01);                                    //设置S段速度参数
    //            // 执行点位运动（绝对定位模式）
    //            LTDMC.dmc_pmove_unit(0, axis, position, 1 /* 绝对定位模式 */);

    //            // 等待当前轴运动完成
    //            while (LTDMC.dmc_check_done(MyCardNo, axis) == 0)
    //            {
    //                System.Threading.Thread.Sleep(10); // 简单的线程睡眠避免过度占用CPU
    //            }

    //            // Console.WriteLine($"轴 {axis} 运动完成: 目标位置 {position}");
    //        }

    //        Console.WriteLine($"快速定位: X{x}, Y{y}, Z{z}");
    //    }
    //    catch (Exception ex)
    //    {
    //        LogException(ex, "执行G0命令");
    //    }
    //}
    #endregion

    private async Task ExecuteG0Command(double x, double y, double z, double b, double a, ushort cardNo, ushort[] crd, CancellationToken token)
    {
        if (token.IsCancellationRequested)
        {

            LTDMC.dmc_conti_stop_list(0, 0, 1);
            LTDMC.dmc_emg_stop(0);
            return;
        }
        try
        {
            ushort[] axes = { 0, 1, 3, 2 }; //0是X轴，1是Y轴，2是Z轴
            double[] positions = null;
            if (a != 0)
            {
                positions = new double[] { x, y, a, z }; // 目标位置

            }
            else if (b != 0)
            { positions = new double[] { x, y, b, z }; }
            else
            { positions = new double[] { x, y, b, z }; }

            double nStart_Vel, nMax_Vel, nAcc;
            nStart_Vel = 0;
            nMax_Vel = 0;
            nAcc = 0;



            foreach (var axisTarget in axes.Zip(positions, (axis, pos) => new { Axis = axis, Position = pos }))
            {
                switch (axisTarget.Axis)
                {
                    case 0:
                        nStart_Vel = 0;
                        nMax_Vel = FrmMain.xSpeed;
                        nAcc = 0.1;
                        break;
                    case 1:
                        nStart_Vel = 0;
                        nMax_Vel = FrmMain.ySpeed;
                        nAcc = 0.1;
                        break;
                    case 2:
                        nStart_Vel = 0;
                        nMax_Vel = FrmMain.zSpeed;
                        nAcc = 0.1;
                        break;
                    case 3:
                        nStart_Vel = 0;
                        nMax_Vel = FrmMain.uSpeed;
                        nAcc = 0.1;
                        break;
                    default:
                        break;
                }
                ushort statemachine = 0;
                LTDMC.nmc_get_axis_state_machine(cardNo, axisTarget.Axis, ref statemachine); // 获取轴状态机

                if (statemachine != 4) // 如果轴状态机不等于4，表示轴未准备好
                {
                    Console.WriteLine($"轴 {axisTarget.Axis} 未准备好");
                    continue; // 跳过未准备好的轴
                }

                // 设置单轴运动速度曲线
                LTDMC.dmc_set_profile_unit(0, axisTarget.Axis, 0, nMax_Vel, 0.1, 0.1, 200);
                LTDMC.dmc_set_s_profile(0, axisTarget.Axis, 0, 0.02);                                    //设置S段速度参数
                // 执行点位运动（绝对定位模式）
                LTDMC.dmc_pmove_unit(0, axisTarget.Axis, axisTarget.Position, 1 /* 绝对定位模式 */);

                // 等待当前轴运动完成
                while (LTDMC.dmc_check_done(cardNo, axisTarget.Axis) == 0)
                {
                    await Task.Delay(10); // 使用异步延迟避免阻塞主线程
                }

                //  Console.WriteLine($"轴 {axisTarget.Axis} 运动完成: 目标位置 {axisTarget.Position}");
            }

            Console.WriteLine($"执行快速定位: X{x}, Y{y}, Z{z}, B{b}");
        }
        catch (Exception ex)
        {
            LogException(ex, "执行G0命令");
        }
    }


    /// <summary>
    /// `LoadPositionsToBuffer`方法用于将位置数据加载到缓冲区
    /// </summary>
    /// <param name="positionsList"></param>
    /// <param name="cardNo"></param>
    /// <param name="crd"></param>
    /// <param name="axisNum"></param>
    /// <param name="axes"></param>
    /// <param name="positionMode"></param>
    private async void LoadPositionsToBuffer(List<double[]> positionsList, ushort cardNo, ushort crd, ushort axisNum, ushort[] axes, ushort positionMode, CancellationToken token)
    {
        if (token.IsCancellationRequested)
        {
            LTDMC.dmc_conti_stop_list(0, 0, 1);
            LTDMC.dmc_emg_stop(0);
            return;
        }
        try
        {
            try
            {
                ushort enble = 0;
                int LookaheadSegments = 0; //前瞻段数
                double PathError = 0; //允许误差范围，取值范围：非负数,单位：unit
                double LookaheadAcc = 0; //前瞻加速度
                                         //回读连续插补前瞻模式及参数
                                         //LTDMC.dmc_conti_get_lookahead_mode(0, 0, ref enble, ref LookaheadSegments, ref PathError, ref LookaheadAcc);
                                         //LTDMC.dmc_set_arc_limit(0,0,1,0,0);

                //设置连续插补前瞻参数

                LTDMC.dmc_set_vector_profile_unit(0, 0, 0, 34, 0.25, 0.25, 0);
                int ir = LTDMC.dmc_set_profile_limit_unit(0, 0, 34, 3000, 0);
                ir = LTDMC.dmc_set_profile_limit_unit(0, 1, 34, 3000, 0);
                ir = LTDMC.dmc_set_profile_limit_unit(0, 2, 34, 3000, 0);
                ir = LTDMC.dmc_set_vector_profile_limit_by_axis(0, 0, 1);
                LTDMC.dmc_conti_set_lookahead_mode(0, 0, 1, 300, 0.03, 130);
                // 打开连续插补缓冲区
                LTDMC.dmc_conti_open_list(MyCardNo, MyCrd, MyaxisNum, axes);


            }
            catch (Exception ex)
            {
                LogException(ex, "打开连续插补缓冲区");
                return;
            }
            double[] positions1 = new double[3];
            double[] positions2 = new double[1];

            foreach (var positions in positionsList)
            {
                Console.WriteLine($"连续插补定位: X{positions[0]}, Y{positions[1]}, Z{positions[2]},F{positions[3]}");



                positions1[0] = positions[0];
                positions1[1] = positions[1];
                positions1[2] = positions[2];
                positions2[0] = positions[3];

                // 设置插补运动速度曲线
                LTDMC.dmc_set_vector_profile_unit(cardNo, crd, 1, (positions2[0] / 60 * FrmMain.SpindleFeedPer / 100f), 0.25, 0.25, 0);
                //设置插补运动速度曲线的平滑时间
                //LTDMC.dmc_set_vector_s_profile(0, 0, 0, 0.1);
                //连续插补中直线插补指令
                LTDMC.dmc_conti_line_unit(cardNo, crd, axisNum, axes, positions1, positionMode, 0);
            }


            int a = LTDMC.dmc_conti_remain_space(0, 0);
            if (LTDMC.dmc_conti_remain_space(0, 0) < 4990 && GlobalEx.starOrstop == true)
            {
                if (LTDMC.dmc_conti_get_run_state(0, 0) != 0)
                {

                    // await  WaitForG0Completion1(cardNo, axes);//等待G0运动完成

                    LTDMC.dmc_conti_start_list(MyCardNo, MyCrd);//启动连续插补运动
                }

            }


        }
        catch (Exception ex)
        {
            LogException(ex, "加载位置数据到缓冲区");
        }
    }
    /// <summary>
    /// `ParseLine`方法用于解析G代码文件的一行，并返回一个`MotionCommand`对象。
    /// </summary>
    /// <param name="line"></param>
    /// <param name="lastX"></param>
    /// <param name="lastY"></param>
    /// <param name="lastZ"></param>
    /// <param name="lastF"></param>
    /// <param name="lastGCode"></param>
    /// <returns></returns>
    private MotionCommand ParseLine(string line, double lastX, double lastY, double lastZ, double lastB, double lastA, double lastF, int lastGCode)
    {
        int gCode = lastGCode; // 默认使用上一次的G代码
        double? x = null, y = null, z = null, b = null, a = null;
        double? f = null;

        var matches = Regex.Matches(line.ToUpper(), @"([A-Z])([-+]?\d*\.?\d+)");
        foreach (Match match in matches)
        {
            switch (match.Groups[1].Value)
            {
                case "G":
                    gCode = int.Parse(match.Groups[2].Value);
                    break;
                case "X":
                    x = double.Parse(match.Groups[2].Value);
                    break;
                case "Y":
                    y = double.Parse(match.Groups[2].Value);
                    break;
                case "Z":
                    z = double.Parse(match.Groups[2].Value);
                    break;
                case "B":
                    b = double.Parse(match.Groups[2].Value);
                    break;
                case "A":
                    a = double.Parse(match.Groups[2].Value);
                    break;
                case "F":
                    f = double.Parse(match.Groups[2].Value);
                    break;
                default:
                    Console.WriteLine($"指令: {match.Groups[1].Value}");
                    break;
            }
        }

        x = x ?? lastX;//如果x不是null则x保持其原有值不变。如果 x 是 null，则 x 被赋值为 lastX。
        y = y ?? lastY;
        z = z ?? lastZ;
        b = b ?? lastB;
        a = a ?? lastA;
        f = f ?? lastF;

        return new MotionCommand(gCode, x, y, z, b, a, f);
    }

    private ControlSpindle ParseLineTwo(string line)
    {
        int m = 0;
        int? s = 0;
        var matches = Regex.Matches(line.ToUpper(), @"([A-Z])([-+]?\d*\.?\d+)");
        foreach (Match match in matches)
        {
            switch (match.Groups[1].Value)
            {
                case "M":
                    m = int.Parse(match.Groups[2].Value);
                    break;
                case "S":
                    s = int.Parse(match.Groups[2].Value);
                    break;
                default:
                    Console.WriteLine($"指令: {match.Groups[1].Value}");
                    break;
            }
        }
        return new ControlSpindle(m, s);
    }
}

