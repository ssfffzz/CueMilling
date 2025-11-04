using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Assemble;
using csLTDMC;
using Sunny.UI;
using Zazaniao;
using System.Runtime.InteropServices;
using System.Timers;
using System.IO;
using System.Runtime.InteropServices.ComTypes;



namespace 球杆雕铣机
{




    public partial class FrmAuto : UIForm
    {
        //[DllImport("LTDMC.dll")]
        // private static extern int dmc_read_inbit(ushort CardNo, ushort bitno);


        [DllImport("LTDMC.dll", EntryPoint = "dmc_read_inbit", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        public static extern short dmc_read_inbit(UInt16 CardNo, UInt16 bitno);
        private System.Timers.Timer _pollingTimer; // 使用进行硬件状态轮询
        private bool _isRunning = false; // 标记是否正在运行

        // 1.按钮
        private Button startButton = new Button { Text = "Start", Dock = DockStyle.Top };
        private Button cancelButton = new Button { Text = "Cancel", Dock = DockStyle.Top };
        private CancellationTokenSource cancellationTokenSource;
        //1. 窗体中订阅 
        private GCodeExecutor executor;
        string filePath;
        public FrmAuto()
        {

            // 2.设置窗体控件
            this.Controls.Add(startButton);
            this.Controls.Add(cancelButton);

            // 3.绑定事件处理程序
            startButton.Click += btnAutoStart_Click;
            cancelButton.Click += btnStop_Click_1;

            InitializeComponent();

            executor = new GCodeExecutor(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.MyCrd, m_theGbl.m_MotionMotor.MyaxisNum, m_theGbl.m_MotionMotor.axes, m_theGbl.m_MotionMotor.positionMode);
            executor.OnStatusUpdate += GCodeExecutor_OnStatusUpdate;
            SetupHardwareButtonListener();
            startButton.Visible = false;
            cancelButton.Visible = false;
        }

        # region 更新界面显示当前行号
        private void GCodeExecutor_OnStatusUpdate(object sender, string message)
        {
            // 更新界面显示当前行号
            UpdateCurrentLine(message);
        }
        private void UpdateCurrentLine(string message)
        {
            ////////////
           
            int progressValue;
            if (!int.TryParse(message, out progressValue))
            {
                MessageBox.Show("无法转换为整数。");
                return;
            }

            // 
            if (label1.InvokeRequired || progressBar1.InvokeRequired)
            {
                label1.Invoke(new Action(() =>
                {
                    label1.Text = message;
                    progressBar1.Value = progressValue;
                }));
            }
            else
            {
                label1.Text = message;
                progressBar1.Value = progressValue;
            }


            // 写入文件
            Task.Run(() =>
            {
                string logFilePath = "上一次文件记录的行数.txt"; // 你可以指定其他路径
                string logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}\n";

                try
                {
                    File.AppendAllText(logFilePath, logMessage);
                }
                catch (Exception ex)
                {
                    // 处理文件写入异常
                    //MessageBox.Show($"文件写入失败: {ex.Message}");
                }
            });


            //////////////
            //lstInfo.Items.Clear();//清空列表
            //// 使用 Invoke 确保在 UI 线程上更新界面
            //if (lstInfo.InvokeRequired)
            //{
            //    lstInfo.Invoke(new Action(() => lstInfo.Items.Insert(0, message)));
            //}
            //else
            //{
            //    lstInfo.Items.Insert(0, message);
            //}
            // currentProgress1(Convert.ToInt32(message));
        }

        #endregion
        #region  IO 刷新
        private void SetupHardwareButtonListener()
        {
            // 初始化定时器，定期检查硬件按钮状态
            _pollingTimer = new System.Timers.Timer(100); // 设置间隔时间为毫秒
            _pollingTimer.Elapsed += CheckHardwareButtonState;
            _pollingTimer.AutoReset = true; // 
            _pollingTimer.Start();
        }

        private void CheckHardwareButtonState(object sender, ElapsedEventArgs e)
        {
            if (_isRunning) return; // 如果已经在运行

            // 调用dmc_read_inbit读取IO 
            bool isButtonPressed = IsHardwareButtonPressed();

            if (isButtonPressed)
            {
                _isRunning = true;

                this.Invoke((Action)(() => ControlLaserCard()));
            }
        }

        private bool IsHardwareButtonPressed()
        {
            const ushort CardNo = 0; // 假设只有一个控制卡，编号为0
            const ushort BitNo = 999; // IO 0设置成自己的IO地址啊


            int status = dmc_read_inbit(CardNo, BitNo);

            // 返回值为1表示按钮被按下，0表示未按下
            return status == 1;
        }
        private async void ControlLaserCard()
        {
            // 执行控制雷赛板卡的具体逻辑

            // await NewMethod();
            _isRunning = false;
        }
        // 提取的清理方法
        private void CleanupPollingTimer()
        {
            if (_pollingTimer != null)
            {
                _pollingTimer.Stop();
                _pollingTimer.Dispose();
                _pollingTimer = null; // 确保指针被设置为null
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            CleanupPollingTimer();
        }


        #endregion
        //创建全局单例类
        private GlobalEx m_theGbl = GlobalEx.GetInstance();
        Tools m_Tools = GlobalEx.GetInstance().m_Tools;
        //  CancellationTokenSource cts=new CancellationTokenSource();

        //  CancellationToken token;

        public static List<String> ALLFEILE = new List<String>();   //上载的原始文件

        private void 选择文件_Click(object sender, EventArgs e)
        {
            //openFileDialog1.InitialDirectory = System.AppContext.BaseDirectory+"data";//最终要用这个注释里的文件目录
            openFileDialog1.InitialDirectory = "C:\\Users\\Administrator\\Desktop\\雕铣机";
            openFileDialog1.Title = "请选择要加工的文件";
            openFileDialog1.Filter = "所有文件|*.*|数据文件|*.nc|文本文件|*.txt";
            openFileDialog1.FilterIndex = 2;
            openFileDialog1.Multiselect = false;

            DialogResult dr = openFileDialog1.ShowDialog();
            if (dr == DialogResult.OK)
            {
                选择加工文件的路径.Text = openFileDialog1.FileName;


                //string s1 = Convert.ToString(GlobalEx.gCodeLines[0].Command[1]);
                //string s2 =  Convert.ToString ( GlobalEx.gCodeLines[1].Command_X);
            }


            //try
            //{
            //    string[] lines = File.ReadAllLines(openFileDialog1.FileName);
            //    for (int i = 0; i < lines.Length; i++)
            //    {
            //        ALLFEILE.Add(lines[i]);//添加进文件链表
            //    }

            //}
            //catch { }
        }

        //模式选择
        private void RunMode_CheckChanged(object sender, EventArgs e)
        {
            if (rdoPleatManul.Checked)
            {
                m_theGbl.m_RunMode.m_Manul = true;
                m_theGbl.m_RunMode.m_SemiAuto = false;
                m_theGbl.m_RunMode.m_Auto = false;
            }
            else
            {
                m_theGbl.m_RunMode.m_Manul = false;
                m_theGbl.m_RunMode.m_SemiAuto = false;
                m_theGbl.m_RunMode.m_Auto = true;
                //m_theGbl.m_PlateStation.plateCurrentNum = 1;
            }
        }

        private string CurrentTime
        {
            get { return DateTime.Now.ToString("HH:mm:ss"); }
        }
        private string StartTime = string.Empty;


        public static bool starOrstop = false;
        /// <summary>
        /// 启动自动运行
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btnAutoStart_Click(object sender, EventArgs e)
        {
            //5.如果已经有正在运行的任务，则先取消它
            if (cancellationTokenSource != null)
            {
                cancellationTokenSource.Cancel();
            }

            //6. 创建新的 CancellationTokenSource
            cancellationTokenSource = new CancellationTokenSource();

            try
            {
                await NewMethod(cancellationTokenSource.Token);

            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("任务被取消");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"任务发生错误: {ex.Message}");
            }





            if (!_isRunning)
            {
                //启动与停止
                //  GlobalEx.starOrstop = true;
                _isRunning = true;
                // ControlLaserCard();
            }
        }

        /// <summary>
        /// 启动自动运行方法调用
        /// </summary>
        /// <returns></returns>
        private async Task NewMethod(CancellationToken token)
        {
            GlobalEx.starOrstop = true;
            //  cts = new CancellationTokenSource();
            //token = new CancellationToken();
            //token = cts.Token;
            //提示信息          
            DialogResult dr = MessageBox.Show("确认启动设备？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (dr == DialogResult.Cancel)
                return;

            if (!m_theGbl.m_PlateStation.plateHomed || m_theGbl.m_RunMode.m_Manul)
            {
                if (!m_theGbl.m_PlateStation.plateHomed)
                {
                    MessageBox.Show("设备请回安全位置！", "提示");
                }
                if (m_theGbl.m_RunMode.m_Manul)
                {
                    MessageBox.Show("请将设备打到自动运行模式！", "提示");
                }
                return;
            }
            m_theGbl.m_PlateStation.plateAutoStart = !m_theGbl.m_PlateStation.plateAutoStart;

            if (m_theGbl.m_PlateStation.plateAutoStart)
            {
                StartTime = CurrentTime;
                this.btnAutoStart.FillColor = Color.Green;
                this.btnPause.FillHoverColor = Color.Green;
                this.btnBackHome.Enabled = false;
                this.lblHomedStatus.Text = "设备运行中";
                btnAutoStart.Text = "启动中";
            }

            filePath = openFileDialog1.FileName; // G代码文件路径

            if (GlobalEx.starOrstop)
            {
                // var executor = new GCodeExecutor(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.MyCrd, m_theGbl.m_MotionMotor.MyaxisNum, m_theGbl.m_MotionMotor.axes, m_theGbl.m_MotionMotor.positionMode);
                await executor.ExecuteFile(filePath, token, Convert.ToInt32(num_Dist.Text.Trim()));

                //progressBar1.Maximum = CountLines(filePath);
                //label1.Text = progressBar1.Maximum.ToString("D7");

                //var task = executor.ExecuteFile(filePath, token, Convert.ToInt32(lbl_TotalProduct.Text.Trim()));   
                //try
                //{
                //    await task;
                //}
                //catch (OperationCanceledException)
                //{
                //    Console.WriteLine("任务已取消");
                //}


                this.btnAutoStart.FillColor = Color.FromArgb(80, 160, 255);
                this.btnBackHome.Enabled = true;
                this.lblHomedStatus.Text = "设备加工完成！";
                if (LTDMC.dmc_read_outbit(m_theGbl.m_MotionMotor.usCardNum, 0) == 0)
                {
                    LTDMC.dmc_write_outbit(m_theGbl.m_MotionMotor.usCardNum, 0, 1);
                    LTDMC.dmc_write_outbit(m_theGbl.m_MotionMotor.usCardNum, 2, 1);
                }
                m_theGbl.m_PlateStation.plateAutoStart = false;
                FrmMain.plateSpindleAir = false;
                btnAutoStart.Text = "启动";
            }
        }
        private string lastFilePath = null;
        private int lastCount = 0;
        /// <summary>
        /// /////////////////////////////////////////////
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer1_Tick(object sender, EventArgs e)
        {
            //if (lstInfo.Items.Count > 0)//更新数据
            //{
            //    string itemString = lstInfo.Items[0].ToString();
            //    if (int.TryParse(itemString, out int progressValue))
            //    {
            //        currentProgress1(progressValue);
            //    }
            //    else
            //    {
            //        //Console.WriteLine("无法将 lstInfo.Items 中的项转换为整数");
            //    }
            //}
            

            //读取文件总数
            UpdateProgressBar(filePath);



            if (m_theGbl.m_PlateStation.plateAutoStart && (!m_theGbl.m_PlateStation.plateAutoPause))
            {
                if (StartTime != "")
                {
                    TimeSpan timeDifference = DateTime.Now - Convert.ToDateTime(StartTime);
                    this.labTime.Text = timeDifference.ToString(@"hh\:mm\:ss");
                }

            }

            if (!m_theGbl.m_PlateStation.plateAutoStart && m_theGbl.m_PlateStation.plateHomed)
            {
                this.lblHomedStatus.Text = "设备待机中";
            }
            //this.labNum.Text = m_theGbl.m_PlateStation.plateCurrentNum.ToString();
        }

        private void FrmAuto_Load(object sender, EventArgs e)
        {

            timer1.Start();
            if (m_theGbl.m_RunMode.m_Auto)
            {
                rdoPleatAuto.Checked = true;
            }
            else
            {
                rdoPleatManul.Checked = true;
            }
            m_theGbl.m_PlateStation.plateAutoStart = false;//报错是因为没有实例化对象
            m_theGbl.m_PlateStation.plateAutoPause = false;
            //m_theGbl.m_PlateStation.ReadMovePoints();
        }

        private async void btnBackHome_Click(object sender, EventArgs e)
        {
            if (m_theGbl.m_PlateStation.plateAutoStart)
            {
                MessageBox.Show("请打到手动状态", "提示");
                return;
            }
            this.lblHomedStatus.Text = "设备回安全位置中......";
            btnBackHome.FillColor = Color.GreenYellow;
            btnBackHome.FillHoverColor = Color.GreenYellow;
            btnBackHome.ForeColor = Color.Black;
            m_theGbl.m_PlateStation.plateHomed = false;
            await Task.Run(new Action(() =>
            {
                m_theGbl.m_MotionMotor.Move4D();
            }));
            m_theGbl.m_PlateStation.plateHomed = true;
            btnBackHome.FillColor = Color.FromArgb(80, 160, 255);
            btnBackHome.ForeColor = Color.White;
            this.lblHomedStatus.Text = "设备到达安全位置";
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (LTDMC.dmc_conti_get_run_state(0, 0) == 0)
            {
                //暂停连续插补
                LTDMC.dmc_conti_pause_list(0, 0);
            }
            else if (LTDMC.dmc_conti_get_run_state(0, 0) == 1) //1：暂停中
            {
                // 继续连续插补
                LTDMC.dmc_conti_start_list(0, 0);
            }


            //1.	检查自动化是否启动
            if (!m_theGbl.m_PlateStation.plateAutoStart)
            {
                return;
            }
            //2.	切换暂停状态  •	作用：切换 plateAutoPause 的状态
            m_theGbl.m_PlateStation.plateAutoPause = !m_theGbl.m_PlateStation.plateAutoPause;
            if (m_theGbl.m_PlateStation.plateAutoPause)
            {

                this.lblHomedStatus.Text = "设备已暂停";
                this.btnPause.Text = "继续执行";
                this.btnPause.FillColor = Color.Yellow;
                this.btnPause.FillHoverColor = Color.Yellow;
                this.btnPause.ForeColor = Color.Black;
                //if (LTDMC.dmc_conti_get_run_state(0, 0) == 0)//0：运动中(检查当前运行状态 LTDMC.dmc_conti_get_run_state(0, 0) 是否为 0（表示运行）。)
                //{
                //    //暂停连续插补
                //    //LTDMC.dmc_conti_pause_list(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.MyCrd);
                //    LTDMC.dmc_conti_pause_list(0,0);
                //}
            }
            else
            {
                this.lblHomedStatus.Text = "设备运行中";
                this.btnPause.Text = "暂停";
                this.btnPause.FillColor = Color.FromArgb(80, 160, 255);
                this.btnPause.ForeColor = Color.White;
                this.btnPause.FillHoverColor = Color.FromArgb(80, 160, 255);
                //if (LTDMC.dmc_conti_get_run_state(0, 0) == 1) //1：暂停中

                //{
                //    //LTDMC.dmc_conti_start_list(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.MyCrd);
                //    LTDMC.dmc_conti_start_list(0,0);
                //}


            }
        }

        private void btnStop_Click_1(object sender, EventArgs e)
        {


            //cts.Cancel();
            // 如果有正在运行的任务，则取消它
            cancellationTokenSource?.Cancel();
            Console.WriteLine("取消请求已发送");


            LTDMC.dmc_conti_close_list(0, 0);
            LTDMC.dmc_conti_stop_list(0, 0, 1);

            //启动与停止
            GlobalEx.starOrstop = false;
            CleanupPollingTimer();
            if (LTDMC.dmc_read_outbit(m_theGbl.m_MotionMotor.usCardNum, 0) == 0)
            {
                LTDMC.dmc_write_outbit(m_theGbl.m_MotionMotor.usCardNum, 0, 1);
            }

            this.btnAutoStart.FillColor = Color.FromArgb(80, 160, 255);
            this.btnPause.FillColor = Color.FromArgb(80, 160, 255);
            this.btnBackHome.Enabled = true;
            this.lblHomedStatus.Text = "设备停止中.....！";
            m_theGbl.m_PlateStation.plateAutoStart = false;
            m_theGbl.m_PlateStation.plateAutoPause = false;
            FrmMain.plateSpindleAir = false;
            m_theGbl.m_MotionMotor.AbsMove(m_theGbl.m_MotionMotor.m_nAxis_Z, 30);
            m_theGbl.m_MotionMotor.WaitStop(m_theGbl.m_MotionMotor.m_nAxis_Z);
            btnAutoStart.Text = "启动";
        }


        private void FrmAuto_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
        }

        #region 



        /// <summary>
        /// 计算文件的行数
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        //private int CountLines(string filePath)
        //{
        //    const int bufferSize = 1_048_576; // 1MB缓冲区
        //    var lineCount = 0;

        //    using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
        //    using (var reader = new StreamReader(stream, Encoding.UTF8))
        //    {
        //        char[] buffer = new char[bufferSize];
        //        int charsRead;

        //        while ((charsRead = reader.ReadBlock(buffer, 0, bufferSize)) > 0)
        //        {
        //            for (int i = 0; i < charsRead; i++)
        //            {
        //                if (buffer[i] == '\n') lineCount++;
        //            }
        //        }
        //    }

        //    return lineCount;
        //}
        /// <summary>
        /// 计算文件的行数
        /// </summary>
        public int CountLines(string filePath)
        {
            const char LF = '\n';
            const char CR = '\r';
            int lineCount = 0;
            byte[] buffer = new byte[1024 * 1024]; // 1MB缓冲区

            try
            {

                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    int bytesRead;
                    while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                    {

                        for (int i = 0; i < bytesRead; i++)
                        {
                            if (buffer[i] == LF) lineCount++;
                            else if (buffer[i] == CR)
                            {
                                lineCount++;

                                if (i + 1 < bytesRead && buffer[i + 1] == LF) i++;
                            }
                        }
                    }
                }
                return lineCount;
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

            return lineCount;

        }

        private void UpdateProgressBar(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {

                return;
            }

            if (!File.Exists(filePath))
            {

                return;
            }

            if (filePath != lastFilePath)
            {
                lastCount = CountLines(filePath);
                lastFilePath = filePath;
            }

            progressBar1.Maximum = lastCount;
            label2.Text = progressBar1.Maximum.ToString("D7");
        }

        /// <summary>
        /// 更新进度条
        /// </summary>
        /// <param name="currentProgress"></param>
        private void currentProgress1(int currentProgress)
        {

            // 直接更新值
            if (Convert.ToInt32(label1.Text) >= Convert.ToInt32(label2.Text))
            {

                // 安全跨线程更新
                if (progressBar1.InvokeRequired)
                {
                    progressBar1.Invoke(new Action(() => progressBar1.Value = currentProgress));
                    label2.Text = progressBar1.Value.ToString("D7");
                }
                else
                {
                    progressBar1.Value = currentProgress;
                    label2.Text = progressBar1.Value.ToString("D7");
                }
            }

        }





        #endregion

    
    }
}
