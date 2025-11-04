using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zazaniao;//引用
using csLTDMC;
using Sunny.UI;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Runtime.InteropServices;
using Assemble;
using static System.Windows.Forms.AxHost;
using System.Threading;
using Sunny.UI.Win32;

namespace 球杆雕铣机
{
    public class MotionEx
    {
        public MotionEx()
        {

        }

        //创建全局单例类      
        Tools m_Tools = new Tools();

        public ushort usCardNum = 0;   //轴卡的卡号
        public bool m_bInited = false;  //运控控制卡初始化标志位
        public const int m_AxisNum = 4; //轴的数量
        public bool m_bStop = false;    //轴停止运行标志位
        public ushort MyCrd = 0; // 坐标系编号
        public ushort MyaxisNum = 3; // 参与插补的轴数
        public ushort[] axes = new ushort[] { 0, 1, 2 }; // 轴号数组 (X:0, Y:1, Z:2)
        public ushort positionMode = 1; // 绝对坐标模式


        //公共参数
        public double XYZDistance = 10; //位移量
        public double UAngle = 90; //位移量

        //公共参数
        public double m_XZero = 0; //位移量
        public double m_YZero = 0; //位移量
        public double m_ZZero = 0;
        public double m_UZero = 0;

        //轴号
        public ushort m_nAxis_X = 0;//X轴
        public ushort m_nAxis_Y = 1;//Y轴
        public ushort m_nAxis_Z = 2;//Z轴
        public ushort m_nAxis_U = 3;//旋转轴      

        //定义轴脉冲和编码器脉冲比（可在配置文件中配置）
        //x轴配有编码器，一转4000个脉冲，ab相
        //假如电机转一圈需要6400个脉冲，编码器转一圈需要4000个脉冲，比率为6400/4000
        public double m_dAxis_E_Ratio = 6400.0 / 4000;

        //定义轴缩放系数（可在配置文件中配置）
        public double m_dAxis_X_Scale = 1000;   //m_dAxis_X_Scale个脉冲走1mm
        public double m_dAxis_Y_Scale = 1000;   //m_dAxis_Y_Scale个脉冲走1mm
        public double m_dAxis_Z_Scale = 1000;   //m_dAxis_Z_Scale个脉冲走1mm
        public double m_dAxis_U_Scale = 2500;   //m_dAxis_U_Scale个脉冲转1度,U轴走的是度数

        //轴减速比系数
        public double m_dAxis_X_Ratio = 1;
        public double m_dAxis_Y_Ratio = 1;
        public double m_dAxis_Z_Ratio = 1;
        public double m_dAxis_U_Ratio = 18;


        //主轴进给百分比
        public double m_SpindleFeedPer = 50;

        //轴细分系数
        public int m_dAxis_X_Pluse = 10000;
        public int m_dAxis_Y_Pluse = 10000;
        public int m_dAxis_Z_Pluse = 10000;
        public int m_dAxis_U_Pluse = 10000;

        //轴导程系数
        public double m_dAxis_X_Lead = 5;
        public double m_dAxis_Y_Lead = 5;
        public double m_dAxis_Z_Lead = 5;
        public double m_dAxis_U_Lead = 360;

        //定义输入口（可在配置文件中配置）
        public int m_nIn_HandWheel_X = 0;       //手摇轮X
        public int m_nIn_Stop = 1;              //急停
        public int m_nIn_HandWheel_Y = 2;       //手摇轮Y
        public int m_nIn_ReachSpeed = 3;         //主轴电机转速到达
        public int m_nIn_HandWheel_Z = 4;       //手摇轮Z
        public int m_nIn_HandWheel_U = 5;       //手摇轮U
        public int m_nIn_HandWheel_One = 6;       //手摇轮一倍率
        public int m_nIn_HandWheel_Ten = 7;       //手摇轮十倍率

        //定义输出口（可在配置文件中配置）
        public short m_nOut_SpindleMotor = 0;   //主轴电机
        public short m_nOut_WaterPump = 1;      //水泵
        public short m_nOut_SpindleBlowAir = 2;      //主轴吹气

        //定义轴运动速度（单位：pulse/s）
        public double m_dAxis_X_Start_Speed = 2;//x轴运动速度
        public double m_dAxis_X_Home_Speed = 20;
        public double m_dAxis_X_Manual_Speed = 10;
        public double m_dAxis_X_Auto_Speed = 30;

        public double m_dAxis_Y_Start_Speed = 2;//y轴运动速度
        public double m_dAxis_Y_Home_Speed = 20;
        public double m_dAxis_Y_Manual_Speed = 10;
        public double m_dAxis_Y_Auto_Speed = 30;

        public double m_dAxis_Z_Start_Speed = 2;//z轴运动速度
        public double m_dAxis_Z_Home_Speed = 20;
        public double m_dAxis_Z_Manual_Speed = 10;
        public double m_dAxis_Z_Auto_Speed = 30;

        public double m_dAxis_U_Start_Speed = 2;//u轴运动速度
        public double m_dAxis_U_Home_Speed = 20;
        public double m_dAxis_U_Manual_Speed = 10;
        public double m_dAxis_U_Auto_Speed = 30;

        public double m_dAxis_Inter_Start_Speed = 2;//插补运动速度
        public double m_dAxis_Inter_Manual_Speed = 10;
        public double m_dAxis_Inter_Auto_Speed = 30;



        //定义运动加速度（可在界面修改）(单位：pulse/ms2)
        public double m_dAxis_X_Acc = 0.2;     //x轴运动加速度
        public double m_dAxis_Y_Acc = 0.2;     //u轴运动加速度
        public double m_dAxis_Z_Acc = 0.2;     //z轴运动加速度
        public double m_dAxis_U_Acc = 0.2;     //u轴运动加速度
        public double m_dAxis_Inter_Acc = 0.2; //插补运动加速度

        //轴回零偏移
        public double m_dAxis_X_HomeOffset = 0;
        public double m_dAxis_Y_HomeOffset = 0;
        public double m_dAxis_Z_HomeOffset = 0;
        public double m_dAxis_U_HomeOffset = 0;

        //定义复位方向（可在配置文件中配置）:1正向复位；-1负向复位
        public int m_nAxis_X_Home_Dir = -1;     //x复位方向
        public int m_nAxis_Y_Home_Dir = -1;     //y复位方向
        public int m_nAxis_Z_Home_Dir = -1;     //z复位方向
        public int m_nAxis_U_Home_Dir = -1;     //u复位方向

        //相机和控制卡程序通讯超时（单位：ms）
        public int m_nCam_Time_Out = 10000;

        //运动控制卡配置文件（可在配置文件中配置）
        public string m_strCfg = "VBT";


        #region 读取运动控制参数 （配置文件路径"$\\data\\MoveParams.ini"）
        //（先把已有MoveParams.ini文件复制过来）
        public void ReadMoveParams()
        {
            //获取exe所在路径
            string str = System.Environment.CurrentDirectory + "\\";
            //运动参数文件路径
            string strFile = str + "data\\MoveParams.ini";

            //创建文件夹
            m_Tools.CreateAllDirectory(strFile);

            //获取手摇轮X输入口端口号
            m_nIn_HandWheel_X = m_Tools.GetPrivateProfileInt("In", "HandWheel_X", 0, strFile);
            m_Tools.WritePrivateProfileStringEx("In", "HandWheel_X", m_nIn_HandWheel_X.ToString(), strFile);

            //获取急停输入口端口号
            m_nIn_Stop = m_Tools.GetPrivateProfileInt("In", "Stop", 1, strFile);
            m_Tools.WritePrivateProfileStringEx("In", "Stop", m_nIn_Stop.ToString(), strFile);

            //获取手摇轮Y输入口端口号
            m_nIn_HandWheel_Y = m_Tools.GetPrivateProfileInt("In", "HandWheel_Y", 2, strFile);
            m_Tools.WritePrivateProfileStringEx("In", "HandWheel_Y", m_nIn_HandWheel_Y.ToString(), strFile);

            //获取主轴转速到达输入口端口号
            m_nIn_ReachSpeed = m_Tools.GetPrivateProfileInt("In", "ReachSpeed", 3, strFile);
            m_Tools.WritePrivateProfileStringEx("In", "ReachSpeed", m_nIn_ReachSpeed.ToString(), strFile);

            //获取手摇轮Z输入口端口号
            m_nIn_HandWheel_Z = m_Tools.GetPrivateProfileInt("In", "HandWheel_Z", 4, strFile);
            m_Tools.WritePrivateProfileStringEx("In", "HandWheel_Z", m_nIn_HandWheel_Z.ToString(), strFile);

            //获取手摇轮U输入口端口号
            m_nIn_HandWheel_U = m_Tools.GetPrivateProfileInt("In", "HandWheel_U", 5, strFile);
            m_Tools.WritePrivateProfileStringEx("In", "HandWheel_U", m_nIn_HandWheel_U.ToString(), strFile);

            //获取手摇轮一倍率输入口端口号
            m_nIn_HandWheel_One = m_Tools.GetPrivateProfileInt("In", "HandWheel_One", 6, strFile);
            m_Tools.WritePrivateProfileStringEx("In", "HandWheel_One", m_nIn_HandWheel_One.ToString(), strFile);

            //获取手摇轮十倍率输入口端口号
            m_nIn_HandWheel_Ten = m_Tools.GetPrivateProfileInt("In", "HandWheel_Ten", 7, strFile);
            m_Tools.WritePrivateProfileStringEx("In", "HandWheel_Ten", m_nIn_HandWheel_Ten.ToString(), strFile);

            //获取主轴电机输出口端口号
            m_nOut_SpindleMotor = (short)m_Tools.GetPrivateProfileInt("Out", "SpindleMotor", 0, strFile);
            m_Tools.WritePrivateProfileStringEx("Out", "SpindleMotor", m_nOut_SpindleMotor.ToString(), strFile);

            //获取水泵输出口端口号
            m_nOut_WaterPump = (short)m_Tools.GetPrivateProfileInt("Out", "WaterPump", 1, strFile);
            m_Tools.WritePrivateProfileStringEx("Out", "WaterPump", m_nOut_WaterPump.ToString(), strFile);

            //获取x轴电机脉冲和编码器脉冲比       
            m_dAxis_E_Ratio = m_Tools.GetPrivateProfileDouble("Scale", "ERatio", 6400.0 / 4000, strFile);
            m_Tools.WritePrivateProfileStringEx("Scale", "ERatio", m_dAxis_E_Ratio.ToString(), strFile);

            //获取x轴缩放       
            m_dAxis_X_Scale = m_Tools.GetPrivateProfileDouble("Scale", "X", 1000, strFile);
            m_Tools.WritePrivateProfileStringEx("Scale", "X", m_dAxis_X_Scale.ToString(), strFile);

            //获取y轴缩放
            m_dAxis_Y_Scale = m_Tools.GetPrivateProfileDouble("Scale", "Y", 1000, strFile);
            m_Tools.WritePrivateProfileStringEx("Scale", "Y", m_dAxis_Y_Scale.ToString(), strFile);

            //获取z轴缩放
            m_dAxis_Z_Scale = m_Tools.GetPrivateProfileDouble("Scale", "Z", 1000, strFile);
            m_Tools.WritePrivateProfileStringEx("Scale", "Z", m_dAxis_Z_Scale.ToString(), strFile);

            //获取u轴缩放
            m_dAxis_U_Scale = m_Tools.GetPrivateProfileDouble("Scale", "U", 10000.0 / 360.0, strFile);
            m_Tools.WritePrivateProfileStringEx("Scale", "U", m_dAxis_U_Scale.ToString(), strFile);

            //获取主轴进给百分比
            m_SpindleFeedPer = m_Tools.GetPrivateProfileDouble("Scale", "SpindleFeedPer", 50, strFile);
            m_Tools.WritePrivateProfileStringEx("Scale", "SpindleFeedPer", m_SpindleFeedPer.ToString(), strFile);


            //获取XYZ运动定长距离
            XYZDistance = m_Tools.GetPrivateProfileDouble("Distance", "moveDis", 10, strFile);
            m_Tools.WritePrivateProfileStringEx("Distance", "moveDis", XYZDistance.ToString(), strFile);

            //获取U运动角度
            UAngle = m_Tools.GetPrivateProfileDouble("Distance", "moveAng", 90, strFile);
            m_Tools.WritePrivateProfileStringEx("Distance", "moveAng", UAngle.ToString(), strFile);

            //获取X轴原点位置
            m_XZero = m_Tools.GetPrivateProfileDouble("Distance", "XZreo", 0, strFile);
            m_Tools.WritePrivateProfileStringEx("Distance", "XZreo", m_XZero.ToString(), strFile);

            //获取Y轴原点位置
            m_YZero = m_Tools.GetPrivateProfileDouble("Distance", "YZreo", 0, strFile);
            m_Tools.WritePrivateProfileStringEx("Distance", "YZreo", m_YZero.ToString(), strFile);

            //获取Z轴原点位置
            m_ZZero = m_Tools.GetPrivateProfileDouble("Distance", "ZZreo", 0, strFile);
            m_Tools.WritePrivateProfileStringEx("Distance", "ZZreo", m_ZZero.ToString(), strFile);

            //获取U轴原点位置
            m_UZero = m_Tools.GetPrivateProfileDouble("Distance", "UZreo", 0, strFile);
            m_Tools.WritePrivateProfileStringEx("Distance", "UZreo", m_UZero.ToString(), strFile);

            //获取x轴启动速度
            m_dAxis_X_Start_Speed = m_Tools.GetPrivateProfileDouble("Speed", "X_Start", 10, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "X_Start", m_dAxis_X_Start_Speed.ToString(), strFile);

            //获取x轴回原点速度
            m_dAxis_X_Home_Speed = m_Tools.GetPrivateProfileDouble("Speed", "X_Home", 50, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "X_Home", m_dAxis_X_Home_Speed.ToString(), strFile);

            //获取x轴手动速度
            m_dAxis_X_Manual_Speed = m_Tools.GetPrivateProfileDouble("Speed", "X_Manual", 50, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "X_Manual", m_dAxis_X_Manual_Speed.ToString(), strFile);

            //获取x轴自动速度
            m_dAxis_X_Auto_Speed = m_Tools.GetPrivateProfileDouble("Speed", "X_Auto", 100, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "X_Auto", m_dAxis_X_Auto_Speed.ToString(), strFile);

            //获取y轴启动速度
            m_dAxis_Y_Start_Speed = m_Tools.GetPrivateProfileDouble("Speed", "Y_Start", 10, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Y_Start", m_dAxis_Y_Start_Speed.ToString(), strFile);

            //获取y轴回原点速度
            m_dAxis_Y_Home_Speed = m_Tools.GetPrivateProfileDouble("Speed", "Y_Home", 50, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Y_Home", m_dAxis_Y_Home_Speed.ToString(), strFile);

            //获取y轴手动速度
            m_dAxis_Y_Manual_Speed = m_Tools.GetPrivateProfileDouble("Speed", "Y_Manual", 50, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Y_Manual", m_dAxis_Y_Manual_Speed.ToString(), strFile);

            //获取y轴自动速度
            m_dAxis_Y_Auto_Speed = m_Tools.GetPrivateProfileDouble("Speed", "Y_Auto", 100, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Y_Auto", m_dAxis_Y_Auto_Speed.ToString(), strFile);

            //获取z轴启动速度
            m_dAxis_Z_Start_Speed = m_Tools.GetPrivateProfileDouble("Speed", "Z_Start", 10, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Z_Start", m_dAxis_Z_Start_Speed.ToString(), strFile);

            //获取z轴回原点速度
            m_dAxis_Z_Home_Speed = m_Tools.GetPrivateProfileDouble("Speed", "Z_Home", 50, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Z_Home", m_dAxis_Z_Home_Speed.ToString(), strFile);

            //获取z轴手动速度
            m_dAxis_Z_Manual_Speed = m_Tools.GetPrivateProfileDouble("Speed", "Z_Manual", 50, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Z_Manual", m_dAxis_Z_Manual_Speed.ToString(), strFile);

            //获取z轴自动速度
            m_dAxis_Z_Auto_Speed = m_Tools.GetPrivateProfileDouble("Speed", "Z_Auto", 100, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Z_Auto", m_dAxis_Z_Auto_Speed.ToString(), strFile);

            //获取u轴启动速度
            m_dAxis_U_Start_Speed = m_Tools.GetPrivateProfileDouble("Speed", "U_Start", 10, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "U_Start", m_dAxis_U_Start_Speed.ToString(), strFile);

            //获取u轴回原点速度
            m_dAxis_U_Home_Speed = m_Tools.GetPrivateProfileDouble("Speed", "U_Home", 50, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "U_Home", m_dAxis_U_Home_Speed.ToString(), strFile);

            //获取u轴手动速度
            m_dAxis_U_Manual_Speed = m_Tools.GetPrivateProfileDouble("Speed", "U_Manual", 50, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "U_Manual", m_dAxis_U_Manual_Speed.ToString(), strFile);

            //获取u轴自动速度
            m_dAxis_U_Auto_Speed = m_Tools.GetPrivateProfileDouble("Speed", "U_Auto", 100, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "U_Auto", m_dAxis_U_Auto_Speed.ToString(), strFile);

            //获取插补启动速度
            m_dAxis_Inter_Start_Speed = m_Tools.GetPrivateProfileDouble("Speed", "Inter_Start", 10, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Inter_Start", m_dAxis_Inter_Start_Speed.ToString(), strFile);

            //获取插补手动速度
            m_dAxis_Inter_Manual_Speed = m_Tools.GetPrivateProfileDouble("Speed", "Inter_Manual", 50, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Inter_Manual", m_dAxis_Inter_Manual_Speed.ToString(), strFile);

            //获取插补自动速度
            m_dAxis_Inter_Auto_Speed = m_Tools.GetPrivateProfileDouble("Speed", "Inter_Auto", 100, strFile);
            m_Tools.WritePrivateProfileStringEx("Speed", "Inter_Auto", m_dAxis_Inter_Auto_Speed.ToString(), strFile);

            //获取x轴加速度
            m_dAxis_X_Acc = m_Tools.GetPrivateProfileDouble("Acc", "X_Acc", 0.01, strFile);
            m_Tools.WritePrivateProfileStringEx("Acc", "X_Acc", m_dAxis_X_Acc.ToString(), strFile);

            //获取y轴加速度
            m_dAxis_Y_Acc = m_Tools.GetPrivateProfileDouble("Acc", "Y_Acc", 0.01, strFile);
            m_Tools.WritePrivateProfileStringEx("Acc", "Y_Acc", m_dAxis_Y_Acc.ToString(), strFile);

            //获取z轴加速度
            m_dAxis_Z_Acc = m_Tools.GetPrivateProfileDouble("Acc", "Z_Acc", 0.01, strFile);
            m_Tools.WritePrivateProfileStringEx("Acc", "Z_Acc", m_dAxis_Z_Acc.ToString(), strFile);

            //获取u轴加速度
            m_dAxis_U_Acc = m_Tools.GetPrivateProfileDouble("Acc", "U_Acc", 0.01, strFile);
            m_Tools.WritePrivateProfileStringEx("Acc", "U_Acc", m_dAxis_U_Acc.ToString(), strFile);

            //获取插补加速度
            m_dAxis_Inter_Acc = m_Tools.GetPrivateProfileDouble("Acc", "Inter_Acc", 0.01, strFile);
            m_Tools.WritePrivateProfileStringEx("Acc", "Inter_Acc", m_dAxis_Inter_Acc.ToString(), strFile);

            //获取x轴复位方向
            m_nAxis_X_Home_Dir = m_Tools.GetPrivateProfileInt("HomeDir", "X", -1, strFile);
            m_Tools.WritePrivateProfileStringEx("HomeDir", "X", m_nAxis_X_Home_Dir.ToString(), strFile);

            //获取y轴复位方向
            m_nAxis_Y_Home_Dir = m_Tools.GetPrivateProfileInt("HomeDir", "Y", -1, strFile);
            m_Tools.WritePrivateProfileStringEx("HomeDir", "Y", m_nAxis_Y_Home_Dir.ToString(), strFile);

            //获取z轴复位方向
            m_nAxis_Z_Home_Dir = m_Tools.GetPrivateProfileInt("HomeDir", "Z", -1, strFile);
            m_Tools.WritePrivateProfileStringEx("HomeDir", "Z", m_nAxis_Z_Home_Dir.ToString(), strFile);

            //获取U轴复位方向
            m_nAxis_U_Home_Dir = m_Tools.GetPrivateProfileInt("HomeDir", "U", -1, strFile);
            m_Tools.WritePrivateProfileStringEx("HomeDir", "U", m_nAxis_U_Home_Dir.ToString(), strFile);

            //获取X轴单圈脉冲数
            m_dAxis_X_Pluse = m_Tools.GetPrivateProfileInt("Mechanical", "X_Pulse", 10000, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "X_Pulse", m_dAxis_X_Pluse.ToString(), strFile);

            //获取Y轴单圈脉冲数
            m_dAxis_Y_Pluse = m_Tools.GetPrivateProfileInt("Mechanical", "Y_Pulse", 10000, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "Y_Pulse", m_dAxis_Y_Pluse.ToString(), strFile);

            //获取Z轴单圈脉冲数
            m_dAxis_Z_Pluse = m_Tools.GetPrivateProfileInt("Mechanical", "Z_Pulse", 10000, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "Z_Pulse", m_dAxis_Z_Pluse.ToString(), strFile);

            //获取U轴单圈脉冲数
            m_dAxis_U_Pluse = m_Tools.GetPrivateProfileInt("Mechanical", "U_Pulse", 10000, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "U_Pulse", m_dAxis_U_Pluse.ToString(), strFile);

            //获取X轴导程
            m_dAxis_X_Lead = m_Tools.GetPrivateProfileDouble("Mechanical", "X_Lead", 10, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "X_Lead", m_dAxis_X_Lead.ToString(), strFile);

            //获取Y轴导程
            m_dAxis_Y_Lead = m_Tools.GetPrivateProfileDouble("Mechanical", "Y_Lead", 10, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "Y_Lead", m_dAxis_Y_Lead.ToString(), strFile);

            //获取Z轴导程
            m_dAxis_Z_Lead = m_Tools.GetPrivateProfileDouble("Mechanical", "Z_Lead", 10, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "Z_Lead", m_dAxis_Z_Lead.ToString(), strFile);

            //获取U轴导程
            m_dAxis_U_Lead = m_Tools.GetPrivateProfileDouble("Mechanical", "U_Lead", 10, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "U_Lead", m_dAxis_U_Lead.ToString(), strFile);

            //获取X轴减速比
            m_dAxis_X_Ratio = m_Tools.GetPrivateProfileDouble("Mechanical", "X_Ratio", 1, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "X_Ratio", m_dAxis_X_Ratio.ToString(), strFile);

            //获取Y轴减速比
            m_dAxis_Y_Ratio = m_Tools.GetPrivateProfileDouble("Mechanical", "Y_Ratio", 1, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "Y_Ratio", m_dAxis_Y_Ratio.ToString(), strFile);

            //获取Z轴减速比
            m_dAxis_Z_Ratio = m_Tools.GetPrivateProfileDouble("Mechanical", "Z_Ratio", 1, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "Z_Ratio", m_dAxis_Z_Ratio.ToString(), strFile);

            //获取U轴减速比
            m_dAxis_U_Ratio = m_Tools.GetPrivateProfileDouble("Mechanical", "U_Ratio", 1, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "U_Ratio", m_dAxis_U_Ratio.ToString(), strFile);

            //获取X轴回零偏移
            m_dAxis_X_HomeOffset = m_Tools.GetPrivateProfileDouble("Mechanical", "X_HomeOffset", 0, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "X_HomeOffset", m_dAxis_X_HomeOffset.ToString(), strFile);

            //获取Y轴回零偏移
            m_dAxis_Y_HomeOffset = m_Tools.GetPrivateProfileDouble("Mechanical", "Y_HomeOffset", 0, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "Y_HomeOffset", m_dAxis_Y_HomeOffset.ToString(), strFile);

            //获取Z轴回零偏移
            m_dAxis_Z_HomeOffset = m_Tools.GetPrivateProfileDouble("Mechanical", "Z_HomeOffset", 0, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "Z_HomeOffset", m_dAxis_Z_HomeOffset.ToString(), strFile);

            //获取U轴回零偏移
            m_dAxis_U_HomeOffset = m_Tools.GetPrivateProfileDouble("Mechanical", "U_HomeOffset", 0, strFile);
            m_Tools.WritePrivateProfileStringEx("Mechanical", "U_HomeOffset", m_dAxis_U_HomeOffset.ToString(), strFile);

            //获取相机和运动控制卡通讯超时
            m_nCam_Time_Out = m_Tools.GetPrivateProfileInt("TimeOut", "Cam", 10000, strFile);
            m_Tools.WritePrivateProfileStringEx("TimeOut", "Cam", m_nCam_Time_Out.ToString(), strFile);

            //获取运动控制板卡配置文件
            m_strCfg = m_Tools.GetPrivateProfileString("运动控制卡配置文件", "Card1", "VBT", strFile);
            m_Tools.WritePrivateProfileStringEx("运动控制卡配置文件", "Card1", m_strCfg, strFile);
            //配置文件完整路径
            m_strCfg = System.Environment.CurrentDirectory + "\\data\\" + m_strCfg;
        }
        #endregion

        #region 初始化运动控制控卡
        public bool InitCard()
        {
            //定长运动是绝对相对运动，连续运动是JOG运动
            //1.建立通讯
            //2.初始化轴
            //3.轴配置
            //4.复位流程

            //读取运动控制参数
            ReadMoveParams();

            //轴号
            m_nAxis_X = 0;
            m_nAxis_Y = 1;
            m_nAxis_Z = 2;
            m_nAxis_U = 3;

            try
            {
                short sNum = LTDMC.dmc_board_init();//获取卡数量
                if (sNum <= 0 || sNum > 8)
                {
                    MessageBox.Show("初始化卡失败!", "出错");
                }

                ushort usNum = 0;
                ushort[] arrusCardList = new ushort[8];
                uint[] arrunCardTypes = new uint[8];
                //功 能：获取控制卡硬件 ID 号
                //参 数：CardNun 返回初始化成功的卡数
                //CardTypeList 返回控制卡固件类型数组
                //CardIdList 返回控制卡硬件 ID 号数组，卡号按从小到大顺序排列
                //返回值：错误代码
                //注 意：参数 CardTypeList 类型为十六进制
                short sRtn;

                sRtn = LTDMC.dmc_get_CardInfList(ref usNum, arrunCardTypes, arrusCardList);
                if (sRtn != 0)
                {
                    MessageBox.Show("获取卡信息失败!");
                }
                usCardNum = arrusCardList[0];

                //设置脉冲当量
                LTDMC.dmc_set_equiv(usCardNum, m_nAxis_X, m_dAxis_X_Pluse * m_dAxis_X_Ratio / m_dAxis_X_Lead);
                LTDMC.dmc_set_equiv(usCardNum, m_nAxis_Y, m_dAxis_Y_Pluse * m_dAxis_Y_Ratio / m_dAxis_Y_Lead);
                LTDMC.dmc_set_equiv(usCardNum, m_nAxis_Z, m_dAxis_Z_Pluse * m_dAxis_Z_Ratio / m_dAxis_Z_Lead);
                LTDMC.dmc_set_equiv(usCardNum, m_nAxis_U, m_dAxis_U_Pluse * m_dAxis_U_Ratio / m_dAxis_U_Lead);
                bool BState = false;
                BusState(ref BState);
                int j = 0;
                while (true)
                {
                    if (BState)
                    {
                        // 使能对应轴
                        for (ushort i = 0; i < m_AxisNum; i++)
                        {
                            sRtn = LTDMC.nmc_set_axis_enable(usCardNum, i);
                        }
                        break;
                    }
                    else
                    {
                        LTDMC.nmc_clear_errcode(usCardNum, 2);//尝试清除总线错误
                        LTDMC.nmc_clear_axis_errcode(usCardNum, m_nAxis_X);//清除总线轴错误码函数
                        LTDMC.nmc_clear_axis_errcode(usCardNum, m_nAxis_Y);
                        LTDMC.nmc_clear_axis_errcode(usCardNum, m_nAxis_Z);
                        LTDMC.nmc_clear_axis_errcode(usCardNum, m_nAxis_U);
                        Thread.Sleep(100);
                        BusState(ref BState);
                    }
                    j++;
                    if (j > 10)
                    {
                        break;
                    }
                }
                return sRtn == 0 ? m_bInited = true : m_bInited = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("控制卡初始化失败!" + ex, "出错");

                return false;
            }
        }
        #endregion

        #region 设置轴偏移量的位置值
        public void SetAxisValue()
        {
            try
            {
                for (ushort i = 0; i < m_AxisNum; i++)
                {
                    LTDMC.nmc_set_offset_pos(0, i, 0);
                }

            }
            catch (Exception)
            {


            }
        }


        #endregion


        #region 获取规划位置
        public double GetCmdPos(ushort nAxis)
        {
            //判断控制卡是否初始化成功
            if (!m_bInited)
                return -99999;

            //定义规划位置
            double prfPos = 0;
            double Pos = 0;
            //读取规划位置
            LTDMC.dmc_get_position_unit(usCardNum, nAxis, ref prfPos);//这里读取的单位是mm
            //读取规划位置
            //sRtn = mc.GT_GetPrfPos(nAxis, out prfPos, 1, out pClock); CommandHandler("GT_GetPrfPos", sRtn);

            //根据轴号获取规划位置，根据对应的轴缩放，把规划位置从pulse单位转成mm单位或度单位
            switch (nAxis)
            {
                case 0:
                    Pos = prfPos;// -(FrmMain.salveZeroValue[0]) / (((m_dAxis_X_Pluse * m_dAxis_X_Ratio) / m_dAxis_X_Lead) + 0.5)  ;
                    break;
                case 1:
                    Pos = prfPos;// - ((FrmMain.salveZeroValue[1] * m_dAxis_X_Ratio) / m_dAxis_X_Lead + 0.5);
                    break;
                case 2:
                    Pos = prfPos;// - ((FrmMain.salveZeroValue[2] * m_dAxis_X_Ratio) / m_dAxis_X_Lead + 0.5);
                    break;
                case 3:
                    Pos = prfPos;// - ((FrmMain.salveZeroValue[3] * m_dAxis_X_Ratio) / m_dAxis_X_Lead + 0.5);
                    break;
                default:
                    break;
            }
            //返回规划位置
            return Pos;
        }
        #endregion

        #region 检测错误代码（根据指令返回值判断错误）
        public void CommandHandler(ushort strCmd, ushort axis, ref ushort usAxisStateMachine)
        {

            string str = "";
            // 读取指定轴状态机           
            LTDMC.nmc_get_axis_state_machine(strCmd, axis, ref usAxisStateMachine);
            switch (usAxisStateMachine)
            {
                case 0:
                    str = string.Format("轴处于未启动状态");
                    MessageBox.Show(str);
                    break;
                case 1:
                    str = string.Format("轴处于启动禁止状态");
                    MessageBox.Show(str);
                    break;
                case 2:
                    str = string.Format("轴处于准备启动状态");
                    MessageBox.Show(str);
                    break;
                case 3:
                    str = string.Format("轴处于启动状态");
                    MessageBox.Show(str);
                    break;
                case 4:
                    //Normal
                    break;
                case 5:
                    str = string.Format("轴处于停止状态");
                    MessageBox.Show(str);
                    break;
                case 6:
                    str = string.Format("轴处于错误触发状态");
                    MessageBox.Show(str);
                    break;
                case 7:
                    str = string.Format("轴处于错误状态");
                    MessageBox.Show(str);
                    break;
                default:
                    break;

            }
        }

        bool cHandler = false;
        //显示所有轴状态机
        public string CommandHandlerShow(ushort strCmd, ushort axis, ref bool cHandler)
        {

            string str = "";
            ushort Axis_State_machine = 0;
            LTDMC.nmc_get_axis_state_machine(strCmd, axis, ref Axis_State_machine);
            switch (Axis_State_machine)// 读取指定轴状态机
            {
                case 0:
                    str = axis + " 轴处于未启动状态";
                    cHandler = false;
                    break;
                case 1:
                    str = axis + " 轴处于启动禁止状态";
                    cHandler = false;
                    break;
                case 2:
                    str = axis + " 轴处于准备启动状态";
                    cHandler = false;
                    break;
                case 3:
                    str = axis + " 轴处于启动状态";
                    cHandler = false;
                    break;
                case 4:
                    str = axis + " 轴处于操作使能状态";
                    cHandler = true;
                    break;
                case 5:
                    str = axis + " 轴处于停止状态";
                    cHandler = false;
                    break;
                case 6:
                    str = axis + " 轴处于错误触发状态";
                    cHandler = false;
                    break;
                case 7:
                    str = axis + " 轴处于错误状态";
                    cHandler = false;
                    break;
            };
            return str;
        }

        bool bState = false;
        //读取总线状态
        public string BusState(ref bool bState)
        {
            ushort usErrorCode = 0;
            string str = "";

            LTDMC.nmc_get_errcode(usCardNum, 2, ref usErrorCode);
            if (usErrorCode == 0)
            {
                str = string.Format("EtherCAT总线正常");
                bState = true;
            }
            else
            {
                str = string.Format("EtherCAT总线出错");
                bState = false;
            }
            return str;
        }
        #endregion

        #region 等待轴运动停止
        public void WaitStop(ushort nAxis)
        {
            //判断控制卡是否初始化成功
            if (!m_bInited)
                return;

            //定义运动控制指令返回值
            short sRtn = 0;

            do
            {
                //处理当前在消息队列中的所有 Windows 消息。
                //交出CPU控制权，让系统可以处理队列中的所有Windows消息. 
                //比如在大运算量循环内，加Application.DoEvents()可以防止界面停止响应
                Application.DoEvents();
                //读取轴状态                
                sRtn = LTDMC.dmc_check_done(usCardNum, nAxis);
                //if (m_theGbl.m_PlateStation.plateManualStop)
                //{
                //    StopAxis(usCardNum, nAxis);
                //    return;
                //}

            }
            //0x400对应二进制10000000000
            //bit位10（索引从0开始）：规划运动标志，规划器运动时置0，静止时置1
            while (sRtn != 1);
        }
        #endregion

        #region 单轴点位JOG运动,dPos单位：mm或度
        //nAxis轴号，dPos位置，dVel速度，dAcc加速度
        //dmc_vmove
        public void Move(ushort nAxis, ushort dir)
        {
            //判断控制卡是否初始化成功
            if (!m_bInited)
                return;

            ushort statemachine;
            double MyStop_Vel, Mys_para, nStart_Vel, nMax_Vel, nAcc;
            MyStop_Vel = 200; //停止速度 200unit/s
            Mys_para = 0.01; //s 段时间           
            statemachine = 0;
            nStart_Vel = 0;
            nMax_Vel = 0;
            nAcc = 0;
            switch (nAxis)
            {
                case 0:
                    nStart_Vel = m_dAxis_X_Start_Speed;
                    nMax_Vel = m_dAxis_X_Manual_Speed;
                    nAcc = m_dAxis_X_Acc;
                    break;
                case 1:
                    nStart_Vel = m_dAxis_Y_Start_Speed;
                    nMax_Vel = m_dAxis_Y_Manual_Speed;
                    nAcc = m_dAxis_Y_Acc;
                    break;
                case 2:
                    nStart_Vel = m_dAxis_Z_Start_Speed;
                    nMax_Vel = m_dAxis_Z_Manual_Speed;
                    nAcc = m_dAxis_Z_Acc;
                    break;
                case 3:
                    nStart_Vel = m_dAxis_U_Start_Speed;
                    nMax_Vel = m_dAxis_U_Manual_Speed;
                    nAcc = m_dAxis_U_Acc;
                    break;
                default:
                    break;
            }

            CommandHandler(usCardNum, nAxis, ref statemachine);//获取轴状态机
            if (statemachine == 4) //监控轴状态机的值，该值等于 4 表示轴状态机处于准备好状态
            {
                LTDMC.dmc_set_profile_unit(usCardNum, nAxis, nStart_Vel, nMax_Vel, nAcc, nAcc, MyStop_Vel); //设置单轴运动速度曲线
                LTDMC.dmc_set_s_profile(usCardNum, nAxis, 0, Mys_para);//速度曲线为 s 形
                LTDMC.dmc_vmove(usCardNum, nAxis, dir); //执行连续运动
            }
        }
        #endregion

        #region 单轴绝对运动,dPos单位：mm或度
        //nAxis轴号，dPos位置，dVel速度，dAcc加速度     
        public void AbsMove(ushort nAxis, double dPos)
        {
            //判断控制卡是否初始化成功
            if (!m_bInited)
                return;

            ushort Myposi_mode, statemachine;
            double MyStop_Vel, Mys_paran, nStart_Vel, nMax_Vel, nAcc, nPos;
            MyStop_Vel = 200; //停止速度 200unit/s
            Mys_paran = 0.01; //s 段时间 
            Myposi_mode = 1; //保留参数 0
            statemachine = 0;
            nStart_Vel = 0;
            nMax_Vel = 0;
            nAcc = 0;
            nPos = 0;
            //根据轴号、轴缩放（单位：脉冲/mm或脉冲/度），把位置（单位：mm或度）转为脉冲，+0.5为了四舍五入
            switch (nAxis)
            {
                case 0:
                    nPos = dPos;
                    nStart_Vel = m_dAxis_X_Start_Speed;
                    nMax_Vel = m_dAxis_X_Manual_Speed;
                    nAcc = m_dAxis_X_Acc;
                    break;
                case 1:
                    nPos = dPos;
                    nStart_Vel = m_dAxis_Y_Start_Speed;
                    nMax_Vel = m_dAxis_Y_Manual_Speed;
                    nAcc = m_dAxis_Y_Acc;
                    break;
                case 2:
                    nPos = dPos;
                    nStart_Vel = m_dAxis_Z_Start_Speed;
                    nMax_Vel = m_dAxis_Z_Manual_Speed;
                    nAcc = m_dAxis_Z_Acc;
                    break;
                case 3:
                    nPos = dPos;
                    nStart_Vel = m_dAxis_U_Start_Speed;
                    nMax_Vel = m_dAxis_U_Manual_Speed;
                    nAcc = m_dAxis_U_Acc;
                    break;
                default:
                    break;
            }

            CommandHandler(usCardNum, nAxis, ref statemachine);//获取轴状态机
            if (statemachine == 4) //监控轴状态机的值，该值等于 4 表示轴状态机处于准备好状态
            {
                LTDMC.dmc_set_profile_unit(usCardNum, nAxis, nStart_Vel, nMax_Vel, nAcc, nAcc, MyStop_Vel); //设置单轴运动速度曲线
                LTDMC.dmc_set_s_profile(usCardNum, nAxis, 0, Mys_paran);           //设置S段速度参数
                LTDMC.dmc_pmove_unit(usCardNum, nAxis, nPos, Myposi_mode);//执行点位运动
                //while (LTDMC.dmc_check_done(usCardNum, nAxis) == 0) //判断轴运动状态，等待运动完成
                //{
                //    Application.DoEvents();
                //}
            }

        }
        #endregion

        #region 单轴相对运动,dPos单位：mm或度
        //nAxis轴号，dPos位置，dVel速度，dAcc加速度     
        public void RelMove(ushort nAxis, double dPos)
        {
            //判断控制卡是否初始化成功
            if (!m_bInited)
                return;

            ushort Myposi_mode, statemachine;
            double MyStop_Vel, Mys_paran, nStart_Vel, nMax_Vel, nAcc, nPos;
            MyStop_Vel = 200; //停止速度 200unit/s
            Mys_paran = 0.01; //s 段时间 
            Myposi_mode = 0; //保留参数 0
            statemachine = 0;
            nStart_Vel = 0;
            nMax_Vel = 0;
            nAcc = 0;
            nPos = 0;
            //根据轴号、轴缩放（单位：脉冲/mm或脉冲/度），把位置（单位：mm或度）转为脉冲，+0.5为了四舍五入
            switch (nAxis)
            {
                case 0:
                    nPos = dPos;
                    nStart_Vel = m_dAxis_X_Start_Speed;
                    nMax_Vel = m_dAxis_X_Manual_Speed;
                    nAcc = m_dAxis_X_Acc;
                    break;
                case 1:
                    nPos = dPos;
                    nStart_Vel = m_dAxis_Y_Start_Speed;
                    nMax_Vel = m_dAxis_Y_Manual_Speed;
                    nAcc = m_dAxis_Y_Acc;
                    break;
                case 2:
                    nPos = dPos;
                    nStart_Vel = m_dAxis_Z_Start_Speed;
                    nMax_Vel = m_dAxis_Z_Manual_Speed;
                    nAcc = m_dAxis_Z_Acc;
                    break;
                case 3:
                    nPos = dPos;
                    nStart_Vel = m_dAxis_U_Start_Speed;
                    nMax_Vel = m_dAxis_U_Manual_Speed;
                    nAcc = m_dAxis_U_Acc;
                    break;
                default:
                    break;
            }

            CommandHandler(usCardNum, nAxis, ref statemachine);//获取轴状态机
            if (statemachine == 4) //监控轴状态机的值，该值等于 4 表示轴状态机处于准备好状态
            {
                LTDMC.dmc_set_profile_unit(usCardNum, nAxis, nStart_Vel, nMax_Vel, nAcc, nAcc, MyStop_Vel); //设置单轴运动速度曲线
                LTDMC.dmc_set_s_profile(usCardNum, nAxis, 0, Mys_paran);           //设置S段速度参数
                LTDMC.dmc_pmove_unit(usCardNum, nAxis, nPos, Myposi_mode);//执行点位运动
                while (LTDMC.dmc_check_done(usCardNum, nAxis) == 0) //判断轴运动状态，等待运动完成
                {
                    Application.DoEvents();
                }
            }

        }
        #endregion

        #region X、Y、Z、U轴点位运动
        //运动顺序：为了防止撞机，z轴先运动到安全位置，u轴运动，然后xy轴运动；xy运动到位，再z运动
        public void Move4D()
        {
            //判断控制卡是否初始化成功
            if (!m_bInited)
                return;

            //Z轴先到安全位置
            AbsMove(m_nAxis_Z, 40);
            WaitStop(m_nAxis_Z);

            //运动X、Y、U轴
            AbsMove(m_nAxis_X, 0);
            AbsMove(m_nAxis_Y, 0);
            AbsMove(m_nAxis_U, 0);
            WaitStop(m_nAxis_U);
            WaitStop(m_nAxis_X);
            WaitStop(m_nAxis_Y);
        }
        #endregion

        #region 单轴回原点
        public void BackHome(ushort nAxis)
        {
            double nStart_Vel = 0;//开始速度
            double nMax_Vel = 0;//最大速度
            int ndir = 0;//轴方向
            double nAcc = 0;//加减速度
            double nHomeOffset = 0;//回零偏移
            switch (nAxis)
            {
                case 0:
                    nStart_Vel = m_dAxis_X_Start_Speed;
                    nMax_Vel = m_dAxis_X_Home_Speed;
                    ndir = m_nAxis_X_Home_Dir;
                    nAcc = m_dAxis_X_Acc;
                    nHomeOffset = m_dAxis_X_HomeOffset;
                    break;
                case 1:
                    nStart_Vel = m_dAxis_Y_Start_Speed;
                    nMax_Vel = m_dAxis_X_Home_Speed;
                    ndir = m_nAxis_Y_Home_Dir;
                    nAcc = m_dAxis_Y_Acc;
                    nHomeOffset = m_dAxis_Y_HomeOffset;
                    break;
                case 2:
                    nStart_Vel = m_dAxis_Z_Start_Speed;
                    nMax_Vel = m_dAxis_Z_Home_Speed;
                    ndir = m_nAxis_Z_Home_Dir;
                    nAcc = m_dAxis_Z_Acc;
                    nHomeOffset = m_dAxis_Z_HomeOffset;
                    break;
                case 3:
                    nStart_Vel = m_dAxis_U_Start_Speed;
                    nMax_Vel = m_dAxis_U_Home_Speed;
                    ndir = m_nAxis_U_Home_Dir;
                    nAcc = m_dAxis_U_Acc;
                    nHomeOffset = m_dAxis_U_HomeOffset;
                    break;
                default:
                    break;
            }
            ushort Mymode, statemachine;
            statemachine = 0;
            Mymode = 33; //回零方式为 33
            CommandHandler(usCardNum, nAxis, ref statemachine);//获取轴状态机
            if (statemachine == 4) //监控轴状态机的值，该值等于 4 表示轴状态机处于准备好状态
            {
                LTDMC.nmc_set_home_profile(usCardNum, nAxis, Mymode, nStart_Vel, nMax_Vel, nAcc, nAcc, nHomeOffset);
                //设置回原点模式 ,设置 0 号轴梯形速度曲线参数
                LTDMC.nmc_home_move(usCardNum, nAxis);//执行回原点运动

            }
        }
        #endregion

        #region 停止单轴运动和紧急停止所有轴
        public void StopAxis(ushort CardNum, ushort nAxis)
        {
            ushort usStopMode = 0;    //制动方式，0：减速停止，1：紧急停止
            double dTdec = 0.1;       //减速时间         
            LTDMC.dmc_set_dec_stop_time(CardNum, nAxis, dTdec);  //设置减速停止时间
            LTDMC.dmc_stop(CardNum, nAxis, usStopMode);
        }

        public void StopAllAxis()
        {
            LTDMC.dmc_emg_stop(usCardNum);
        }
        #endregion

        #region 直线插补
        public void LineUnit(ushort axisnum, ushort[] axislist, double[] targetpos, ushort mode = 0)
        {
            //判断控制卡是否初始化成功
            if (!m_bInited)
                return;

            ushort statemachine;
            double MyStop_Vel, nStart_Vel, nMax_Vel, nAcc;
            MyStop_Vel = 200;
            statemachine = 0;
            nStart_Vel = 0;
            nMax_Vel = 0;
            nAcc = 0;


            //根据轴号、轴缩放（单位：脉冲/mm或脉冲/度），把位置（单位：mm或度）转为脉冲，+0.5为了四舍五入

            nStart_Vel = m_dAxis_Inter_Start_Speed;
            nMax_Vel = m_dAxis_Inter_Manual_Speed;
            nAcc = m_dAxis_Inter_Acc;


            for (ushort Axis = 0; Axis < axisnum; Axis++)
            {
                LTDMC.nmc_get_axis_state_machine(usCardNum, Axis, ref statemachine);//获取轴状态机
                if (statemachine != 4) //监控轴状态机的值，该值等于 4 表示轴状态机处于准备好状态
                {
                    MessageBox.Show("轴状态机错误");
                    return;
                }
            }
            LTDMC.dmc_set_vector_profile_unit(0, 0, nStart_Vel, nMax_Vel, nAcc, nAcc, MyStop_Vel); //设置插补运动速度曲线
            LTDMC.dmc_line_unit(0, 0, axisnum, axislist, targetpos, mode); //执行两轴直线插补运动
            while (LTDMC.dmc_check_done_multicoor(0, 0) == 0)
            //判断坐标系运动状态，等待运动完成
            {
                Application.DoEvents();
            }
        }


        #endregion

        #region 圆弧插补


        #endregion

        #region 获取16位通用输入状态
        public Int16 GetInput()
        {
            //判断控制卡是否初始化成功
            if (!m_bInited)
                return -1;
            ushort MyCardNo, Myportno;
            ulong a;
            Int16 n;
            MyCardNo = 0; //卡号
            Myportno = 0; //IO 口组号


            a = LTDMC.dmc_read_inport(MyCardNo, Myportno);

            //读取指定控制卡的全部输入端口的电平

            n = (Int16)a; //将 ulong 型的 a 强制转换为 int 型的 n
            return (Int16)~n;
        }
        #endregion

        #region 根据输入位获取输入状态(输入位索引从1开始)
        public bool GetInput(int nIndex)
        {
            //判断控制卡是否初始化成功
            if (!m_bInited)
                return false;

            //获取16位通用输入状态
            Int16 status = GetInput();

            //status & 1 << (nIndex - 1)查询nIndex位输入的状态
            //1<<(nIndex - 1)：nIndex位有输入
            //当2者相等，表示nIndex位有输入
            if ((status & 1 << (nIndex)) == (1 << (nIndex)))
                return true;
            else
                return false;

        }
        #endregion


    }

}






