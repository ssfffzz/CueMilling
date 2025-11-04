using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sunny.UI;
using Assemble;
using Zazaniao;
using VBT_Motion;
using csLTDMC;
using static System.Windows.Forms.AxHost;
using System.IO.Ports;
using System.IO;
using System.Threading;

namespace 球杆雕铣机
{
    public delegate void ShowMessageDelegate(string msg); //申明委托
    public delegate void ShowBtnDelegate(string authority);
    public delegate void HideButtonDelegate();
    public delegate void OpenFormDelegate(string name);
    public delegate Task GlobalExDelegate(double speed);



    public partial class FrmMain : UIForm
    {
        public bool aa = false;
        public static double xSpeed;
        public static double ySpeed;
        public static double zSpeed;
        public static double uSpeed;
        public static double SpindleFeedPer;
        public static bool reachSpeed;
        public static int[] salveValue = new int[4];
        public static int[] salveZeroValue = new int[4];
        public static bool plateSpindleAir = false; //主轴吹气标志

        public FrmMain()
        {
            FrmParams frmParams = new FrmParams(OpenFormMethod);
            FrmParamsSec frmParamsSec = new FrmParamsSec(OpenFormMethod);
            FrmOperation frmOperation = new FrmOperation(OpenFormMethod);
            FrmHandWheel frmHandWheel = new FrmHandWheel(OpenFormMethod);
            FrmLogin frmLogin = new FrmLogin(OpenFormMethod);

            InitializeComponent();

        }

        GlobalEx m_theGbl = GlobalEx.GetInstance();
        Tools m_Tools = GlobalEx.GetInstance().m_Tools;

        private void 主界面_Load(object sender, EventArgs e)
        {
            //初始化板卡
            try
            {
                m_theGbl.m_MotionMotor.InitCard();
            }
            catch (Exception)
            {
                m_theGbl.m_AlmInfo.alarmlist.Add(new AlmInfo.AlarmInfo("未找到控制卡, 出错", DateTime.Now.ToString()));
                m_Tools.ErrorLog("错误Log");
            }
            m_theGbl.m_MotionMotor.SetAxisValue();

            Thread.Sleep(20);
            try
            {
                //从伺服驱动器读出来值
                for (int i = 0; i < 4; i++)
                {
                    LTDMC.nmc_get_node_od(0, 2, (ushort)(1001 + i), 24676, 0, 32, ref salveValue[i]);
                    int a = salveValue[i];
                }

                //下面这两行是（伺服读出当前的脉冲值-原点标定时的脉冲值）   除以   每毫米脉冲数
                //FrmMain.salveValue[0] - m_theGbl.m_MotionMotor.m_XZero) /  
                //(m_theGbl.m_MotionMotor.m_dAxis_X_Pluse * m_theGbl.m_MotionMotor.m_dAxis_X_Ratio / m_theGbl.m_MotionMotor.m_dAxis_X_Lead))
                LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, 0, (FrmMain.salveValue[0] - m_theGbl.m_MotionMotor.m_XZero) / (m_theGbl.m_MotionMotor.m_dAxis_X_Pluse * m_theGbl.m_MotionMotor.m_dAxis_X_Ratio / m_theGbl.m_MotionMotor.m_dAxis_X_Lead));
                LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, 1, (FrmMain.salveValue[1] - m_theGbl.m_MotionMotor.m_YZero) / (m_theGbl.m_MotionMotor.m_dAxis_Y_Pluse * m_theGbl.m_MotionMotor.m_dAxis_Y_Ratio / m_theGbl.m_MotionMotor.m_dAxis_Y_Lead));
                LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, 2, (FrmMain.salveValue[2] - m_theGbl.m_MotionMotor.m_ZZero) / (m_theGbl.m_MotionMotor.m_dAxis_Z_Pluse * m_theGbl.m_MotionMotor.m_dAxis_Z_Ratio / m_theGbl.m_MotionMotor.m_dAxis_Z_Lead));
                LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, 3, (FrmMain.salveValue[3] - m_theGbl.m_MotionMotor.m_UZero) / ((m_theGbl.m_MotionMotor.m_dAxis_U_Pluse * m_theGbl.m_MotionMotor.m_dAxis_U_Ratio) / m_theGbl.m_MotionMotor.m_dAxis_U_Lead));
            }
            catch (Exception)
            {


            }


            try
            {
                CommunicationEx.InitializeModbus();

            }
            catch (Exception)
            {
                MessageBox.Show("通讯失败，请重试！", "提示");
                m_theGbl.m_AlmInfo.alarmlist.Add(new AlmInfo.AlarmInfo("通讯初始化失败, 出错", DateTime.Now.ToString()));
                m_Tools.ErrorLog("错误Log");
            }

            OpenForm(new FrmMainTwo());
            m_theGbl.m_RunMode.m_Manul = true;

            m_theGbl.m_PlateStation = new PlateStation(m_theGbl, m_Tools);
            //m_theGbl.m_PlateStation.CreatePlateAlarmThread();  //开启报警线程
            m_theGbl.m_User = new User(m_theGbl, m_Tools);
            m_theGbl.m_User.ReadUsers(); //读取用户信息
            m_theGbl.m_User.m_ShowButton = ShowButton;
            m_theGbl.m_User.m_HideButon = HideBtn;
            //HideBtn();
            timer1.Start();
        }

        //public static async Task<double> RunDelegateAnsyc(GlobalExDelegate globalExDelegate,double value)
        //{
        //    //return await Task.Run(() => globalExDelegate(value));     
        //}

        public static double GETValue(double value)
        {
            return value;
        }

        //打开窗体子程序
        public void OpenForm(Form childFrom)
        {
            //首先判断容器中是否有其它窗体
            foreach (Control item in this.panelForm.Controls)
            {
                if (item is Form)
                {
                    ((Form)item).Close();
                }
            }
            //嵌入新的窗体
            childFrom.TopLevel = false; //将子窗体设置成非顶级控件
            childFrom.Parent = this.panelForm; //设置窗体的容器
            childFrom.Dock = DockStyle.Fill; //随着容器大小自动调整窗体大小
            childFrom.Show();
            childFrom.BringToFront();
        }

        public void OpenForm1(Form childFrom)
        {
            
            //嵌入新的窗体
            childFrom.TopLevel = false; //将子窗体设置成非顶级控件
            childFrom.Parent = this.panelForm; //设置窗体的容器
            childFrom.Dock = DockStyle.Fill; //随着容器大小自动调整窗体大小
            childFrom.Show();
            childFrom.BringToFront();
        }

        private UIForm FindDockContent(string frmName)
        {
            foreach (UIForm item in panelForm.Controls)
            {
                if (item.Text == frmName)
                {
                    return item;
                }
                
            }
            return null;
        }

        private void OpenFormMethod(string formName)
        {
            UIForm frm = FindDockContent(formName);
            if (frm != null)
            {
                frm.BringToFront();
                frm.Focus();
                return;

            }

            switch (formName)
            {
                case "主界面":
                    OpenForm1(new FrmMainTwo());
                    break;
                case "自动页面":

                    OpenForm1(new FrmAuto());
                    break;
                case "手动页面":

                    OpenForm1(new FrmOperation());
                    break;
                case "手动页面2":

                    OpenForm1(new FrmHandWheel());
                    break;
                case "参数设置":

                    OpenForm1(new FrmParams());
                    break;
                case "参数设置2":

                    OpenForm1(new FrmParamsSec());
                    break;
                case "IO监控":

                    OpenForm1(new FrmIo());
                    break;
                case "报警记录":

                    OpenForm1(new FrmAlm());
                    break;


                case "用户设置":

                    OpenForm1(new FrmEditUser());
                    break;


                default:
                    break;
            }


        }

        //隐藏界面切换按钮
        public void HideBtn()
        {
            foreach (var item in panelBtn.Controls)
            {
                if (item is Button)
                {
                    Button btn = item as Button;//as关键字用于在兼容的类型之间执行安全的类型转换
                    btn.Visible = false;

                }
            }
        }
        //显示界面切换按钮
        public void ShowButton(string authority)//authority 权力
        {
            switch (authority)

            {
                case "A":  //管理员
                    foreach (Button item in this.panelBtn.Controls)
                    {
                        item.Visible = true;
                    }
                    break;
                case "B": //技术员
                    foreach (Button item in this.panelBtn.Controls)
                    {
                        if (item.Text == "用户设置")
                        {
                            item.Visible = false;

                        }
                        else
                        {
                            item.Visible = true;
                        }

                    }
                    break;
                case "C": //操作员
                    foreach (Button item in this.panelBtn.Controls)
                    {
                        if (item.Text == "用户设置" || item.Text == "参数设置" || item.Text == "手动页面")
                        {
                            item.Visible = false;

                        }
                        else
                        {
                            item.Visible = true;
                        }

                    }
                    break;
                default:
                    foreach (Button item in this.panelBtn.Controls)
                    {
                        item.Visible = false;
                    }

                    break;
            }

        }

        bool[] HandWheel = new bool[8];


        private void timer1_Tick(object sender, EventArgs e)
        {

            ShowAxisPos();
            xSpeed = FrmMain.GETValue(m_theGbl.m_MotionMotor.m_dAxis_X_Auto_Speed);
            ySpeed = FrmMain.GETValue(m_theGbl.m_MotionMotor.m_dAxis_Y_Auto_Speed);
            zSpeed = FrmMain.GETValue(m_theGbl.m_MotionMotor.m_dAxis_Z_Auto_Speed);
            uSpeed = FrmMain.GETValue(m_theGbl.m_MotionMotor.m_dAxis_U_Auto_Speed);
            SpindleFeedPer = FrmMain.GETValue(m_theGbl.m_MotionMotor.m_SpindleFeedPer);
            try
            {
                if (CommunicationEx.serialPort.IsOpen)
                    ComSuccess.BackColor = Color.Green;
                else
                    ComSuccess.BackColor = Color.Red;
            }
            catch { }

            bool emgStop = m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_Stop);
            if (!emgStop)
            {
                if (LTDMC.dmc_read_outbit(m_theGbl.m_MotionMotor.usCardNum, 0) == 0)
                {
                    LTDMC.dmc_write_outbit(m_theGbl.m_MotionMotor.usCardNum, 0, 1);
                }

                for (ushort i = 0; i < 4; i++)
                {
                    LTDMC.nmc_set_axis_disable(m_theGbl.m_MotionMotor.usCardNum, i);
                }
            }
            reachSpeed = m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_ReachSpeed);






        }

        //打开主页面
        private void btnFrmMain_Click(object sender, EventArgs e)
        {

            //OpenForm(new FrmMainTwo());
            OpenFormMethod(((Button)sender).Text);
        }

        //打开参数页面
        private void btnParamas_Click(object sender, EventArgs e)
        {
            if (m_theGbl.m_RunMode.m_Manul)
            {
                //OpenForm(new FrmParams());
                OpenFormMethod(((Button)sender).Text);
            }
            else
            {
                MessageBox.Show("请切换至手动模式设置");
            }
        }

        //打开手动操作页面
        private void btnOperation_Click(object sender, EventArgs e)
        {
            //OpenForm(new FrmOperation());
            OpenFormMethod(((Button)sender).Text);
        }

        //打开用户参数编辑页面
        private void btnEditUser_Click(object sender, EventArgs e)
        {
            //OpenForm(new FrmEditUser());
            OpenFormMethod(((Button)sender).Text);
        }

        private void btnFrmAuto_Click(object sender, EventArgs e)
        {
            //OpenForm(new FrmAuto());
            OpenFormMethod(((Button)sender).Text);
        }

        private void btnFrmIo_Click(object sender, EventArgs e)
        {
            //OpenForm(new FrmIo());
            OpenFormMethod(((Button)sender).Text);
        }

        private void btnFrmAlm_Click(object sender, EventArgs e)
        {
            //OpenForm(new FrmAlm());
            OpenFormMethod(((Button)sender).Text);
        }

        #region 1.2.3 显示轴位置（指令位置、编码器位置）函数
        private void ShowAxisPos()
        {
            double dPosX, dPosY, dPosZ, dPosU;
            //获取x轴指令位置
            dPosX = m_theGbl.m_MotionMotor.GetCmdPos(m_theGbl.m_MotionMotor.m_nAxis_X);
            //获取y轴指令位置
            dPosY = m_theGbl.m_MotionMotor.GetCmdPos(m_theGbl.m_MotionMotor.m_nAxis_Y);
            //获取z轴指令位置
            dPosZ = m_theGbl.m_MotionMotor.GetCmdPos(m_theGbl.m_MotionMotor.m_nAxis_Z);
            //获取u轴指令位置
            dPosU = m_theGbl.m_MotionMotor.GetCmdPos(m_theGbl.m_MotionMotor.m_nAxis_U);
            //把4轴指令位置格式化成字符串，并在状态栏显示
            string strPos = string.Format("X：{0:F3}毫米 Y：{1:F3}毫米 Z：{2:F3}毫米 U：{3:F3}度", dPosX, dPosY, dPosZ, dPosU);
            toolStripStatusLabel2.Text = strPos;
        }
        #endregion

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            for (ushort i = 0; i < 4; i++)
            {
                LTDMC.nmc_set_axis_disable(m_theGbl.m_MotionMotor.usCardNum, i);
            }
            timer1.Stop();
            // 在窗体关闭时释放资源
            if (CommunicationEx.modbusMaster != null)
                CommunicationEx.modbusMaster.Dispose();

            if (CommunicationEx.serialPort != null && CommunicationEx.serialPort.IsOpen)
                CommunicationEx.serialPort.Close();
        }

        private void flowLayoutPanel1_Click(object sender, EventArgs e)
        {
            OpenForm(new FrmLogin());
        }

        private void btnRetry_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CommunicationEx.serialPort.IsOpen)
                    CommunicationEx.InitializeModbus();
            }
            catch (Exception)
            {


            }

        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
