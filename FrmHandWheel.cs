using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Assemble;
using csLTDMC;
using Sunny.UI;
using Zazaniao;

namespace 球杆雕铣机
{
    public partial class FrmHandWheel : UIForm
    {
        //创建全局单例类
        private GlobalEx m_theGbl = GlobalEx.GetInstance();
        Tools m_Tools = GlobalEx.GetInstance().m_Tools;

        private int _maxSpeed;

        public int MaxSpeed
        {
            get { return _maxSpeed; }
            set
            {
                if (value < 0 || value > 24000)
                {
                    _maxSpeed = 24000;
                }
                else
                _maxSpeed = value;
            }

        }

        public FrmHandWheel(OpenFormDelegate openFormDel)
        {
            this.m_theGbl.openFormDelegate = new OpenFormDelegate( openFormDel);

        }
        public FrmHandWheel()
        {
            InitializeComponent();
            this.MaxSpeed = 24000;
        }

        #region X,Y,Z,U原点标定按钮
        private void btnXHomePosition_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            LTDMC.dmc_emg_stop(0);//急停
            Thread.Sleep(100);
            //提示信息           
            DialogResult dr = MessageBox.Show("确认X轴标定？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (dr == DialogResult.Cancel)
                return;

            //从伺服驱动器读出来值，应该是脉冲
            for (int i = 0; i < 4; i++)
            {
                LTDMC.nmc_get_node_od(0, 2, (ushort)(1001 + i), 24676, 0, 32, ref FrmMain.salveValue[i]);
                int a = FrmMain.salveValue[i];
            }

            //配置文件路径
            string str = System.Environment.CurrentDirectory + "\\";
            string strFile = str + "data\\MoveParams.ini";
            m_Tools.CreateAllDirectory(strFile);

            //把从伺服驱动器读出来值写到ini文件里
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Distance", "XZreo", FrmMain.salveValue[0].ToString(), strFile);

            //然后把位置清零
            LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X, 0);//位置清零
            Thread.Sleep(1000);
            xx[0] = false;
            xx[1] = false;
            xx[2] = false;
            xx[3] = false;
            xx[4] = false;
            xx[5] = false;
            xx[6] = false;
            xx[7] = false;
            timer1.Start();
        }

        private void btnYHomePosition_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            LTDMC.dmc_emg_stop(0);//急停
            Thread.Sleep(100);
            //提示信息           
            DialogResult dr = MessageBox.Show("确认Y轴标定？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (dr == DialogResult.Cancel)
                return;

            //读取伺服绝对值位置值
            for (int i = 0; i < 4; i++)
            {
                LTDMC.nmc_get_node_od(0, 2, (ushort)(1001 + i), 24676, 0, 32, ref FrmMain.salveValue[i]);
                int a = FrmMain.salveValue[i];
            }

            //配置文件路径
            string str = System.Environment.CurrentDirectory + "\\";
            string strFile = str + "data\\MoveParams.ini";
            m_Tools.CreateAllDirectory(strFile);

            m_theGbl.m_Tools.WritePrivateProfileStringEx("Distance", "YZreo", FrmMain.salveValue[1].ToString(), strFile);

            LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y, 0);//位置清零
            Thread.Sleep(1000);
            xx[0] = false;
            xx[1] = false;
            xx[2] = false;
            xx[3] = false;
            xx[4] = false;
            xx[5] = false;
            xx[6] = false;
            xx[7] = false;
            timer1.Start();
        }

        private void btnZHomePosition_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            LTDMC.dmc_emg_stop(0);//急停
            Thread.Sleep(100);
            //提示信息           
            DialogResult dr = MessageBox.Show("确认Z轴标定？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (dr == DialogResult.Cancel)
                return;

            for (int i = 0; i < 4; i++)
            {
                LTDMC.nmc_get_node_od(0, 2, (ushort)(1001 + i), 24676, 0, 32, ref FrmMain.salveValue[i]);
                int a = FrmMain.salveValue[i];
            }

            //配置文件路径
            string str = System.Environment.CurrentDirectory + "\\";
            string strFile = str + "data\\MoveParams.ini";
            m_Tools.CreateAllDirectory(strFile);

            m_theGbl.m_Tools.WritePrivateProfileStringEx("Distance", "ZZreo", FrmMain.salveValue[2].ToString(), strFile);

            LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Z, 0);//位置清零
            Thread.Sleep(1000);
            xx[0] = false;
            xx[1] = false;
            xx[2] = false;
            xx[3] = false;
            xx[4] = false;
            xx[5] = false;
            xx[6] = false;
            xx[7] = false;
            timer1.Start();
        }

        private void btnUHomePosition_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            LTDMC.dmc_emg_stop(0);//急停
            Thread.Sleep(100);
            //提示信息           
            DialogResult dr = MessageBox.Show("确认U轴标定？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            if (dr == DialogResult.Cancel)
                return;

            for (int i = 0; i < 4; i++)
            {
                LTDMC.nmc_get_node_od(0, 2, (ushort)(1001 + i), 24676, 0, 32, ref FrmMain.salveValue[i]);
                int a = FrmMain.salveValue[i];
            }

            //配置文件路径
            string str = System.Environment.CurrentDirectory + "\\";
            string strFile = str + "data\\MoveParams.ini";
            m_Tools.CreateAllDirectory(strFile);

            m_theGbl.m_Tools.WritePrivateProfileStringEx("Distance", "UZreo", FrmMain.salveValue[3].ToString(), strFile);
            Thread.Sleep(100);
            m_theGbl.m_Tools.WritePrivateProfileStringEx("Distance", "UZreo", FrmMain.salveValue[3].ToString(), strFile);

            LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U, 0);//位置清零
            Thread.Sleep(1000);
            xx[0] = false;
            xx[1] = false;
            xx[2] = false;
            xx[3] = false;
            xx[4] = false;
            xx[5] = false;
            xx[6] = false;
            xx[7] = false;
            timer1.Start();
        }
        #endregion

        #region 按钮记录分中位置
        public double dPosXOne = 0;
        public double dPosXTwo = 0;
        public double dPosYOne = 0;
        public double dPosYTwo = 0;
        private void XRecordOne_Click(object sender, EventArgs e)
        {
            //获取x轴指令位置
            dPosXOne = m_theGbl.m_MotionMotor.GetCmdPos(m_theGbl.m_MotionMotor.m_nAxis_X);
            XPositionOne.Text = Convert.ToString(dPosXOne);
        }

        private void XRecordTwo_Click(object sender, EventArgs e)
        {
            //获取x轴指令位置
            dPosXTwo = m_theGbl.m_MotionMotor.GetCmdPos(m_theGbl.m_MotionMotor.m_nAxis_X);
            XPositionTwo.Text = Convert.ToString(dPosXTwo);
            if (XPositionOne.Text != "" && XPositionTwo.Text != "")
            {
                double xCenterPosition = GetCenterPosition(dPosXOne, dPosXTwo);
                XCenterPosition.Text = Convert.ToString(xCenterPosition);
            }
        }

        private void YRecordOne_Click(object sender, EventArgs e)
        {
            //获取Y轴指令位置
            dPosYOne = m_theGbl.m_MotionMotor.GetCmdPos(m_theGbl.m_MotionMotor.m_nAxis_Y);
            YPositionOne.Text = Convert.ToString(dPosYOne);
        }

        private void YRecordTwo_Click(object sender, EventArgs e)
        {
            //获取Y轴指令位置
            dPosYTwo = m_theGbl.m_MotionMotor.GetCmdPos(m_theGbl.m_MotionMotor.m_nAxis_Y);
            YPositionTwo.Text = Convert.ToString(dPosYTwo);
            if (YPositionOne.Text != "" && YPositionTwo.Text != "")
            {
                double yCenterPosition = GetCenterPosition(dPosYOne, dPosYTwo);
                YCenterPosition.Text = Convert.ToString(yCenterPosition);
            }
        }

        private void ClearPosition_Click(object sender, EventArgs e)
        {
            XPositionOne.Text = "";
            YPositionOne.Text = "";
            XPositionTwo.Text = "";
            YPositionTwo.Text = "";
        }

        public double GetCenterPosition(double positionone, double positiontwo)
        {
            return (positionone + positiontwo) / 2;
        }

        #endregion

        private void btnParBackPage_Click(object sender, EventArgs e)
        {
            //this.m_theGbl.openFormDelegate(new FrmOperation());
            m_theGbl.openFormDelegate(((UIButton)sender).Text);
        }

        private ushort GetAxis(int m_nIn_HandWheel)
        {
            ushort usAxis = 0;
            switch (m_nIn_HandWheel)
            {
                case 0:
                    usAxis = 0;
                    break;
                case 2:
                    usAxis = 1;
                    break;
                case 4:
                    usAxis = 2;
                    break;
                case 5:
                    usAxis = 3;
                    break;
                default:
                    break;
            }

            return usAxis;

        }

        bool[] HandWheel = new bool[8];
        bool[] xx = new bool[8];
        private void timer1_Tick(object sender, EventArgs e)
        {

            HandWheel[0] = m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_X);
            HandWheel[2] = m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_Y);
            HandWheel[4] = m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_Z);
            HandWheel[5] = m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_U);
            HandWheel[6] = m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_One);
            HandWheel[7] = m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten);
            ushort m_ax = GetHandWheel();
            ushort statemachine = 0;
            LTDMC.nmc_get_axis_state_machine(m_theGbl.m_MotionMotor.usCardNum, m_ax, ref statemachine);//获取轴状态机
            if (statemachine == 4) //监控轴状态机的值，该值等于 4 表示轴状态机处于准备好状态
            {
                #region
                //    Int16 status1 = m_theGbl.m_MotionMotor.GetInput();
                //    if ((status1 & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_One)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_One)))
                //    {
                //        if (!xx[4])
                //        {
                //            LTDMC.dmc_set_extra_encoder_mode(0, 0, 1, 1);
                //            LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 10, 0);//设置手轮控制方式
                //            xx[4] = true;
                //            xx[5] = false;
                //            xx[0] = false;
                //            xx[1] = false;
                //            xx[2] = false;
                //            xx[3] = false;
                //        }


                //    }
                //    if ((status1 & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten)))
                //    {
                //        if (!xx[5])
                //        {
                //            LTDMC.dmc_set_extra_encoder_mode(0, 0, 1, 1);
                //            LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 100, 0);//设置手轮控制方式
                //            xx[4] = false;
                //            xx[5] = true;
                //            xx[0] = false;
                //            xx[1] = false;
                //            xx[2] = false;
                //            xx[3] = false;
                //        }

                //    }


                //}
                #endregion
                Int16 status = m_theGbl.m_MotionMotor.GetInput();
             
                if ((status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_X)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_X))&& (status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_One)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_One)))
                {

                    if (!xx[0])
                    {
                        LTDMC.dmc_emg_stop(0);//急停
                        Thread.Sleep(200);
                        LTDMC.dmc_set_extra_encoder_mode(0, 0, 1, 1);
                        //if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_One))
                        //{
                        LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 20, 0);//设置手轮控制方式
                        //}
                        //else if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten))
                        //    LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 100, 0);//设置手轮控制方式

                        LTDMC.dmc_handwheel_move(m_theGbl.m_MotionMotor.usCardNum, 0);//启动手轮控制

                        xx[0] = true;
                        xx[1] = false;
                        xx[2] = false;
                        xx[3] = false;
                        xx[4] = false;
                        xx[5] = false;
                        xx[6] = false;
                        xx[7] = false;
       
                    }

               

                }
                if ((status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Y)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Y)) && (status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_One)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_One)))
                {
                    if (!xx[1])
                    {
                        LTDMC.dmc_emg_stop(0);//急停
                        Thread.Sleep(200);
                        LTDMC.dmc_set_extra_encoder_mode(0, 0, 1, 1);
                        //if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_One))
                        //{
                        LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 20, 0);//设置手轮控制方式
                                                                                                         //}
                                                                                                         //else if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten))
                                                                                                         //LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 100, 0);//设置手轮控制方式
                        LTDMC.dmc_handwheel_move(m_theGbl.m_MotionMotor.usCardNum, 1);//启动手轮控制
                        xx[0] = false;
                        xx[1] = true;
                        xx[2] = false;
                        xx[3] = false;
                        xx[4] = false;
                        xx[5] = false;
                        xx[6] = false;
                        xx[7] = false;
                   
                    }

                }
                if ((status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Z)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Z)) && (status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_One)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_One)))
                {
                    if (!xx[2])
                    {
                        LTDMC.dmc_emg_stop(0);//急停
                        Thread.Sleep(200);
                        LTDMC.dmc_set_extra_encoder_mode(0, 0, 1, 1);
                        //if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_One))
                        //{
                        LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 20, 0);//设置手轮控制方式
                        //}
                        //else if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten))
                        //    LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 100, 0);//设置手轮控制方式
                        LTDMC.dmc_handwheel_move(m_theGbl.m_MotionMotor.usCardNum, 2);//启动手轮控制
                        xx[0] = false;
                        xx[1] = false;
                        xx[2] = true;
                        xx[3] = false;
                        xx[4] = false;
                        xx[5] = false;
                        xx[6] = false;
                        xx[7] = false;
          
                    }

                }
                if ((status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_U)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_U)) && (status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_One)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_One)))
                {
                    if (!xx[3])
                    {
                        LTDMC.dmc_emg_stop(0);//急停
                        Thread.Sleep(200);
                        LTDMC.dmc_set_extra_encoder_mode(0, 0, 1, 1);
                        //if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_One))
                        //{
                        LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 20, 0);//设置手轮控制方式
                        //}
                        //else if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten))
                        //    LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 100, 0);//设置手轮控制方式
                        LTDMC.dmc_handwheel_move(m_theGbl.m_MotionMotor.usCardNum, 3);//启动手轮控制
                        xx[0] = false;
                        xx[1] = false;
                        xx[2] = false;
                        xx[3] = true;
                        xx[4] = false;
                        xx[5] = false;
                        xx[6] = false;
                        xx[7] = false;
     
                    }

                }
                if ((status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_X)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_X)) && (status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten)))
                {

                    if (!xx[4])
                    {
                        LTDMC.dmc_emg_stop(0);//急停
                        Thread.Sleep(200);
                        LTDMC.dmc_set_extra_encoder_mode(0, 0, 1, 1);
                        //if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_One))
                        //{
                        LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 100, 0);//设置手轮控制方式
                        //}
                        //else if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten))
                        //    LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 100, 0);//设置手轮控制方式

                        LTDMC.dmc_handwheel_move(m_theGbl.m_MotionMotor.usCardNum, 0);//启动手轮控制

                        xx[0] = false;
                        xx[1] = false;
                        xx[2] = false;
                        xx[3] = false;
                        xx[4] = true;
                        xx[5] = false;
                        xx[6] = false;
                        xx[7] = false;
               
                    }



                }
                if ((status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Y)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Y)) && (status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten)))
                {

                    if (!xx[5])
                    {
                        LTDMC.dmc_emg_stop(0);//急停
                        Thread.Sleep(200);
                        LTDMC.dmc_set_extra_encoder_mode(0, 0, 1, 1);
                        //if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_One))
                        //{
                        LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 100, 0);//设置手轮控制方式
                        //}
                        //else if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten))
                        //    LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 100, 0);//设置手轮控制方式

                        LTDMC.dmc_handwheel_move(m_theGbl.m_MotionMotor.usCardNum, 1);//启动手轮控制

                        xx[0] = false;
                        xx[1] = false;
                        xx[2] = false;
                        xx[3] = false;
                        xx[4] = false;
                        xx[5] = true;
                        xx[6] = false;
                        xx[7] = false;
                   
                    }



                }
                if ((status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Z)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Z)) && (status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten)))
                {

                    if (!xx[6])
                    {
                        LTDMC.dmc_emg_stop(0);//急停
                        Thread.Sleep(200);
                        LTDMC.dmc_set_extra_encoder_mode(0, 0, 1, 1);
                        //if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_One))
                        //{
                        LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 100, 0);//设置手轮控制方式
                        //}
                        //else if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten))
                        //    LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 100, 0);//设置手轮控制方式

                        LTDMC.dmc_handwheel_move(m_theGbl.m_MotionMotor.usCardNum, 2);//启动手轮控制

                        xx[0] = false;
                        xx[1] = false;
                        xx[2] = false;
                        xx[3] = false;
                        xx[4] = false;
                        xx[5] = false;
                        xx[6] = true;
                        xx[7] = false;
           
                    }



                }

                if ((status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_U)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_U)) && (status & 1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten)) == (1 << (m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten)))
                {

                    if (!xx[7])
                    {
                        LTDMC.dmc_emg_stop(0);//急停
                        Thread.Sleep(200);
                        LTDMC.dmc_set_extra_encoder_mode(0, 0, 1, 1);
                        //if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_One))
                        //{
                        LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 100, 0);//设置手轮控制方式
                        //}
                        //else if (m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_Ten))
                        //    LTDMC.dmc_set_handwheel_inmode(m_theGbl.m_MotionMotor.usCardNum, m_ax, 1, 100, 0);//设置手轮控制方式

                        LTDMC.dmc_handwheel_move(m_theGbl.m_MotionMotor.usCardNum, 3);//启动手轮控制

                        xx[0] = false;
                        xx[1] = false;
                        xx[2] = false;
                        xx[3] = false;
                        xx[4] = false;
                        xx[5] = false;
                        xx[6] = false;
                        xx[7] = true;
             
                    }



                }
            }
        }
        ushort usAxis;
        public ushort GetHandWheel()
        {

            if (HandWheel[0])
            {
                usAxis = 0;
            }
            else if (HandWheel[2])
            {
                usAxis = 1;
            }
            else if (HandWheel[4])
            {
                usAxis = 2;
            }
            else if (HandWheel[5])
            {
                usAxis = 3;
            }

            return usAxis;
        }
        private void FrmHandWheel_Load(object sender, EventArgs e)
        {

            //timer1.Start();
        }

        private void FrmHandWheel_FormClosing(object sender, FormClosingEventArgs e)
        {
            //timer1.Stop();
            timer1.Stop();
            LTDMC.dmc_emg_stop(0);//急停
            this.btnOpenHandWheel.Text = "打开手轮";
            this.btnOpenHandWheel.FillColor = Color.FromArgb(80, 160, 255);
        }

        private void SpindleRun_Click(object sender, EventArgs e)
        {

            if (LTDMC.dmc_read_outbit(m_theGbl.m_MotionMotor.usCardNum, 0) == 1)
            {
                DialogResult dr = MessageBox.Show("确认手动启动主轴？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (dr == DialogResult.Cancel)
                    return;

                LTDMC.dmc_write_outbit(m_theGbl.m_MotionMotor.usCardNum, 0, 0);
                SpindleRun.Text = "关闭主轴";
                SpindleRun.FillColor = Color.Green;
            }
            else
            {
                DialogResult dr = MessageBox.Show("确认手动关闭主轴？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (dr == DialogResult.Cancel)
                    return;
                LTDMC.dmc_write_outbit(m_theGbl.m_MotionMotor.usCardNum, 0, 1);
                SpindleRun.Text = "启动主轴";
                SpindleRun.FillColor = Color.FromArgb(80, 160, 255);
            }

        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            try
            {
                int intputValue;
                if (int.TryParse(SpindleSpeed.Text, out intputValue))
                {
                    if (intputValue > MaxSpeed)
                    {
                        SpindleSpeed.Text = MaxSpeed.ToString();
                    }
                }


                int frequency = Convert.ToInt32(Convert.ToDouble(SpindleSpeed.Text) * (400f / 24000f) * 100f);//更具实际情况修改额定值 //
                CommunicationEx.RTU_W_INT32(1, 28693, frequency);
            }
            catch (Exception)
            {
                MessageBox.Show("转速输入有误，请检查！");
            }

        }

        private void btnOpenHandWheel_Click(object sender, EventArgs e)
        {
            if (m_theGbl.m_RunMode.m_Manul)
            {
                //HandWheel[0] = m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_X);
                //HandWheel[2] = m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_Y);
                //HandWheel[4] = m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_Z);
                //HandWheel[5] = m_theGbl.m_MotionMotor.GetInput(m_theGbl.m_MotionMotor.m_nIn_HandWheel_U);
                //if (HandWheel[0] || HandWheel[2] || HandWheel[4] || HandWheel[5])
                //{
                    this.btnOpenHandWheel.Text = "手轮打开中";
                    this.btnOpenHandWheel.FillColor = Color.Green;
                    this.btnOpenHandWheel.FillHoverColor = Color.Green;
                    timer1.Start();

                //}
                //else
                //    MessageBox.Show("请选择其中一个轴！");
            }


            else
            {
                MessageBox.Show("请打到手动状态！");

            }
        }



        private void btnCloseHandWheel_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            LTDMC.dmc_emg_stop(0);//急停
            this.btnOpenHandWheel.Text = "打开手轮";
            this.btnOpenHandWheel.FillColor = Color.FromArgb(80, 160, 255);
        }

        private void btnSpindleAir_Click(object sender, EventArgs e)
        {
            FrmMain.plateSpindleAir = !FrmMain.plateSpindleAir;
            if (FrmMain.plateSpindleAir)
            {
                if (LTDMC.dmc_read_outbit(0, 2) == 1)
                {                    
                    LTDMC.dmc_write_outbit(0, 2, 0);
                }
                this.btnSpindleAir.Text = "关闭吹气";
                this.btnSpindleAir.FillColor = Color.Green;
                this.btnSpindleAir.FillHoverColor = Color.Green;

            }
            else
            {
                if (LTDMC.dmc_read_outbit(0, 2) == 0)
                {
                    LTDMC.dmc_write_outbit(0, 2, 1);
                }
                this.btnSpindleAir.Text = "打开吹气";
                this.btnSpindleAir.FillColor = Color.FromArgb(80, 160, 255);
                this.btnSpindleAir.FillHoverColor = Color.FromArgb(80, 160, 255);
            }
        }
    }
}

