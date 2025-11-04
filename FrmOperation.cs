using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Assemble;
using csLTDMC;
using Sunny.UI;
using Sunny.UI.Win32;
using Zazaniao;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace 球杆雕铣机
{

    public partial class FrmOperation : UIForm
    {
        //创建全局单例类
        private GlobalEx m_theGbl = GlobalEx.GetInstance();
        Tools m_Tools = GlobalEx.GetInstance().m_Tools;

        public bool correctValue = false;

        public FrmOperation(OpenFormDelegate openFormDel)
        {
            this.m_theGbl.openFormDelegate = openFormDel;
        }

        public FrmOperation()
        {
            InitializeComponent();
        }


        #region X Y Z U 回原
        private void BackXHome()
        {
            while (true)
            {
                m_theGbl.m_MotionMotor.BackHome(m_theGbl.m_MotionMotor.m_nAxis_X);
                while (LTDMC.dmc_check_done(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X) == 0)// 判断轴运动状态，等待回零运动完成
                {
                    Application.DoEvents();
                    if (m_theGbl.m_PlateStation.plateManualStop)
                    {
                        m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X);
                        m_theGbl.m_PlateStation.plateManualStop = false;
                        return;
                    }

                }
                ushort state = 0;
                LTDMC.dmc_get_home_result(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X, ref state);//判断回零是否正常完成。
                if (state == 1) //回零正常完成
                {
                    LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X, 0);//位置清零
                    MessageBox.Show("X轴回零完成");
                }
                return;
            }
        }

        private void BackYHome()
        {
            while (true)
            {
                m_theGbl.m_MotionMotor.BackHome(m_theGbl.m_MotionMotor.m_nAxis_Y);
                while (LTDMC.dmc_check_done(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y) == 0)// 判断轴运动状态，等待回零运动完成
                {
                    Application.DoEvents();
                    if (m_theGbl.m_PlateStation.plateManualStop)
                    {
                        m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y);
                        m_theGbl.m_PlateStation.plateManualStop = false;
                        return;
                    }

                }
                ushort state = 0;
                LTDMC.dmc_get_home_result(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y, ref state);//判断回零是否正常完成。
                if (state == 1) //回零正常完成
                {
                    LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y, 0);//位置清零
                    MessageBox.Show("Y轴回零完成");
                }
                return;
            }
        }

        private void BackZHome()
        {
            while (true)
            {
                m_theGbl.m_MotionMotor.BackHome(m_theGbl.m_MotionMotor.m_nAxis_Z);
                while (LTDMC.dmc_check_done(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Z) == 0)// 判断轴运动状态，等待回零运动完成
                {
                    Application.DoEvents();
                    if (m_theGbl.m_PlateStation.plateManualStop)
                    {
                        m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Z);
                        m_theGbl.m_PlateStation.plateManualStop = false;
                        return;
                    }

                }
                ushort state = 0;
                LTDMC.dmc_get_home_result(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Z, ref state);//判断回零是否正常完成。
                if (state == 1) //回零正常完成
                {
                    LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Z, 0);//位置清零
                    MessageBox.Show("Z轴回零完成");
                }
                return;
            }

        }

        private void BackUHome()
        {
            while (true)
            {
                m_theGbl.m_MotionMotor.BackHome(m_theGbl.m_MotionMotor.m_nAxis_U);
                while (LTDMC.dmc_check_done(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U) == 0)// 判断轴运动状态，等待回零运动完成
                {
                    Application.DoEvents();
                    if (m_theGbl.m_PlateStation.plateManualStop)
                    {
                        m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U);
                        m_theGbl.m_PlateStation.plateManualStop = false;
                        return;
                    }

                }
                ushort state = 0;
                LTDMC.dmc_get_home_result(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U, ref state);//判断回零是否正常完成。
                if (state == 1) //回零正常完成
                {
                    LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U, 0);//位置清零
                    MessageBox.Show("Z轴回零完成");
                }
                return;
            }
        }
        #endregion



        #region JOG手动按钮
        private void btn_XJogF_MouseDown(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.Move(m_theGbl.m_MotionMotor.m_nAxis_X, 1);
        }

        private void btn_XJogF_MouseUp(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X);
        }

        private void btn_XJogB_MouseDown(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.Move(m_theGbl.m_MotionMotor.m_nAxis_X, 0);
        }

        private void btn_XJogB_MouseUp(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X);
        }

        private void btn_YJogF_MouseDown(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.Move(m_theGbl.m_MotionMotor.m_nAxis_Y, 1);
        }

        private void btn_YJogF_MouseUp(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y);
        }

        private void btn_YJogB_MouseDown(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.Move(m_theGbl.m_MotionMotor.m_nAxis_Y, 0);
        }

        private void btn_YJogB_MouseUp(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y);
        }

        private void btn_ZJogF_MouseDown(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.Move(m_theGbl.m_MotionMotor.m_nAxis_Z, 1);
        }

        private void btn_ZJogF_MouseUp(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Z);
        }

        private void btn_ZJogB_MouseDown(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.Move(m_theGbl.m_MotionMotor.m_nAxis_Z, 0);
        }

        private void btn_ZJogB_MouseUp(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Z);
        }

        private void btn_UJogF_MouseDown(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.Move(m_theGbl.m_MotionMotor.m_nAxis_U, 1);
        }

        private void btn_UJogF_MouseUp(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U);
        }

        private void btn_UJogB_MouseDown(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.Move(m_theGbl.m_MotionMotor.m_nAxis_U, 0);
        }

        private void btn_UJogB_MouseUp(object sender, MouseEventArgs e)
        {
            m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U);
        }
        #endregion

        #region 定长移动手动按钮
        private void btn_XRun_Click(object sender, EventArgs e)
        {
            if (correctValue)
                return;
            if (rdbAbs.Checked)
            {
                m_theGbl.m_MotionMotor.AbsMove(m_theGbl.m_MotionMotor.m_nAxis_X, m_theGbl.m_MotionMotor.XYZDistance);
                m_theGbl.m_MotionMotor.WaitStop(m_theGbl.m_MotionMotor.m_nAxis_X);
            }
            else
            {
                m_theGbl.m_MotionMotor.RelMove(m_theGbl.m_MotionMotor.m_nAxis_X, m_theGbl.m_MotionMotor.XYZDistance);
                m_theGbl.m_MotionMotor.WaitStop(m_theGbl.m_MotionMotor.m_nAxis_X);
            }
        }

        private void btn_YRun_Click(object sender, EventArgs e)
        {
            if (correctValue)
                return;
            if (rdbAbs.Checked)
            {
                m_theGbl.m_MotionMotor.AbsMove(m_theGbl.m_MotionMotor.m_nAxis_Y, m_theGbl.m_MotionMotor.XYZDistance);
                m_theGbl.m_MotionMotor.WaitStop(m_theGbl.m_MotionMotor.m_nAxis_Y);
            }
            else
            {
                m_theGbl.m_MotionMotor.RelMove(m_theGbl.m_MotionMotor.m_nAxis_Y, m_theGbl.m_MotionMotor.XYZDistance);
                m_theGbl.m_MotionMotor.WaitStop(m_theGbl.m_MotionMotor.m_nAxis_Y);
            }
        }

        private void btn_ZRun_Click(object sender, EventArgs e)
        {
            if (correctValue)
                return;
            if (rdbAbs.Checked)
            {
                m_theGbl.m_MotionMotor.AbsMove(m_theGbl.m_MotionMotor.m_nAxis_Z, m_theGbl.m_MotionMotor.XYZDistance);
                m_theGbl.m_MotionMotor.WaitStop(m_theGbl.m_MotionMotor.m_nAxis_Z);
            }
            else
            {
                m_theGbl.m_MotionMotor.RelMove(m_theGbl.m_MotionMotor.m_nAxis_Z, m_theGbl.m_MotionMotor.XYZDistance);
                m_theGbl.m_MotionMotor.WaitStop(m_theGbl.m_MotionMotor.m_nAxis_Z);
            }
        }

        private void btn_URun_Click(object sender, EventArgs e)
        {
            if (correctValue)
                return;

            if (rdbAbs.Checked)
            {
                m_theGbl.m_MotionMotor.AbsMove(m_theGbl.m_MotionMotor.m_nAxis_U, m_theGbl.m_MotionMotor.UAngle);
                m_theGbl.m_MotionMotor.WaitStop(m_theGbl.m_MotionMotor.m_nAxis_U);
            }
            else
            {
                m_theGbl.m_MotionMotor.RelMove(m_theGbl.m_MotionMotor.m_nAxis_U, m_theGbl.m_MotionMotor.UAngle);
                m_theGbl.m_MotionMotor.WaitStop(m_theGbl.m_MotionMotor.m_nAxis_U);
            }
                
        }

        #endregion

        private void btnStop_Click(object sender, EventArgs e)
        {

        }

        private void btnParNextPage_Click(object sender, EventArgs e)
        {
            //m_theGbl.openFormDelegate(new FrmHandWheel());
            m_theGbl.openFormDelegate(((UIButton)sender).Text);
        }

        private void btn_InterpolationRun_Click(object sender, EventArgs e)
        {
            ushort usAxisNum = 0;
            ushort[] axislist;
            double[] distance;
            if (rdb_XYAxis.Checked)
            {
                usAxisNum = 2;
                axislist = new ushort[] { m_theGbl.m_MotionMotor.m_nAxis_X, m_theGbl.m_MotionMotor.m_nAxis_Y };
                distance = new double[] { Convert.ToDouble(tbx_distanceLineX.Text), Convert.ToDouble(tbx_distanceLineY.Text) };
            }
            else
            {
                usAxisNum = 3;
                axislist = new ushort[] { m_theGbl.m_MotionMotor.m_nAxis_X, m_theGbl.m_MotionMotor.m_nAxis_Y, m_theGbl.m_MotionMotor.m_nAxis_Z };
                distance = new double[] { Convert.ToDouble(tbx_distanceLineX.Text), Convert.ToDouble(tbx_distanceLineY.Text), Convert.ToDouble(tbx_distanceLineZ.Text) };
            }
            if (rdb_Rel.Checked)
            {
                m_theGbl.m_MotionMotor.LineUnit(usAxisNum, axislist, distance, 0);
            }
            else
            {
                m_theGbl.m_MotionMotor.LineUnit(usAxisNum, axislist, distance, 1);
            }
        }


        private void btn_StopLine_Click(object sender, EventArgs e)
        {
            LTDMC.dmc_emg_stop(m_theGbl.m_MotionMotor.usCardNum);
        }

        #region X,Y,Z,U使能或使能按钮
        bool[] enable = new bool[MotionEx.m_AxisNum];
        private void uiButton4_Click(object sender, EventArgs e)
        {
            enable[0] = !enable[0];
            ushort statemachine = 0;
            if (enable[0])
            {
                LTDMC.nmc_get_axis_state_machine(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X, ref statemachine);
                if (statemachine == 4) //监控轴状态机的值，该值等于 4 表示轴状态机处于准备好状态
                {
                    LTDMC.nmc_set_axis_disable(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X);
                    XEnable.Text = "X轴失能";
                    XEnable.FillHoverColor = Color.Red;
                    XEnable.FillColor = Color.Red;
                }
            }
            else
            {
                LTDMC.nmc_get_axis_state_machine(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X, ref statemachine);
                if (statemachine != 4) //监控轴状态机的值，该值等于 4 表示轴状态机处于准备好状态
                {
                    LTDMC.nmc_set_axis_enable(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X);
                    XEnable.Text = "X轴使能";
                    XEnable.FillHoverColor = Color.FromArgb(80, 160, 255);
                    XEnable.FillColor = Color.FromArgb(80, 160, 255);
                }
            }
        }
        private void uiButton3_Click(object sender, EventArgs e)
        {
            enable[1] = !enable[1];
            ushort statemachine = 0;
            if (enable[1])
            {
                LTDMC.nmc_get_axis_state_machine(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y, ref statemachine);
                if (statemachine == 4) //监控轴状态机的值，该值等于 4 表示轴状态机处于准备好状态
                {
                    LTDMC.nmc_set_axis_disable(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y);
                    YEnable.Text = "Y轴失能";
                    YEnable.FillHoverColor = Color.Red;
                    YEnable.FillColor = Color.Red;
                }
            }
            else
            {
                LTDMC.nmc_get_axis_state_machine(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y, ref statemachine);
                if (statemachine != 4) //监控轴状态机的值，该值等于 4 表示轴状态机处于准备好状态
                {
                    LTDMC.nmc_set_axis_enable(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y);
                    YEnable.Text = "Y轴使能";
                    YEnable.FillHoverColor = Color.FromArgb(80, 160, 255);
                    YEnable.FillColor = Color.FromArgb(80, 160, 255);
                }
            }
        }

        private void ZEnable_Click(object sender, EventArgs e)
        {
            enable[2] = !enable[2];
            ushort statemachine = 0;
            if (enable[2])
            {
                LTDMC.nmc_get_axis_state_machine(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Z, ref statemachine);
                if (statemachine == 4) //监控轴状态机的值，该值等于 4 表示轴状态机处于准备好状态
                {
                    LTDMC.nmc_set_axis_disable(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Z);
                    ZEnable.Text = "Z轴失能";
                    ZEnable.FillHoverColor = Color.Red;
                    ZEnable.FillColor = Color.Red;
                }
            }
            else
            {

                LTDMC.nmc_get_axis_state_machine(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Z, ref statemachine);
                if (statemachine != 4) //监控轴状态机的值，该值等于 4 表示轴状态机处于准备好状态
                {
                    LTDMC.nmc_set_axis_enable(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Z);
                    ZEnable.Text = "Z轴使能";
                    ZEnable.FillHoverColor = Color.FromArgb(80, 160, 255);
                    ZEnable.FillColor = Color.FromArgb(80, 160, 255);
                }
            }
        }

        private void UEnable_Click(object sender, EventArgs e)
        {
            enable[3] = !enable[3];
            ushort statemachine = 0;
            if (enable[3])
            {
                LTDMC.nmc_get_axis_state_machine(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U, ref statemachine);
                if (statemachine == 4) //监控轴状态机的值，该值等于 4 表示轴状态机处于准备好状态
                {
                    LTDMC.nmc_set_axis_disable(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U);
                    UEnable.Text = "U轴失能";
                    UEnable.FillHoverColor = Color.Red;
                    UEnable.FillColor = Color.Red;
                }
            }
            else
            {

                LTDMC.nmc_get_axis_state_machine(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U, ref statemachine);
                if (statemachine != 4) //监控轴状态机的值，该值等于 4 表示轴状态机处于准备好状态
                {
                    LTDMC.nmc_set_axis_enable(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U);
                    UEnable.Text = "U轴使能";
                    UEnable.FillHoverColor = Color.FromArgb(80, 160, 255);
                    UEnable.FillColor = Color.FromArgb(80, 160, 255);
                }
            }
        }

        #endregion

        private void FrmOperation_Load(object sender, EventArgs e)
        {
            tbxDistance.Text = Convert.ToString(m_theGbl.m_MotionMotor.XYZDistance);
            tbxAngle.Text = Convert.ToString(m_theGbl.m_MotionMotor.UAngle);
            txbInterpolation_StartVel.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_Inter_Start_Speed);
            txbInterpolation_MaxVel.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_Inter_Manual_Speed);
            txbInterpolation_AccTime.Text = Convert.ToString(m_theGbl.m_MotionMotor.m_dAxis_Inter_Acc);
        }

        private void tbxAngle_Leave(object sender, EventArgs e)
        {
            correctValue = false;
            bool isValidNumber = Regex.IsMatch(tbxAngle.Text, @"^[-+]?\d*(\.\d+)?$");

            if (isValidNumber)
            {
                try
                {
                    m_theGbl.m_MotionMotor.UAngle = Convert.ToDouble(tbxAngle.Text.Trim());
                }
                catch (Exception)
                {

                    MessageBox.Show("输入的内容不正确，请重新输入");
                    correctValue = true;
                    tbxAngle.Text = "";
                    tbxAngle.Focus();
                }

            }
            else
            {
                MessageBox.Show("输入的内容不正确，请重新输入");
                correctValue = true;
                tbxAngle.Text = "";
                tbxAngle.Focus();
            }

            //配置文件路径
            string str = System.Environment.CurrentDirectory + "\\";
            string strFile = str + "data\\MoveParams.ini";
            m_Tools.CreateAllDirectory(strFile);

            m_theGbl.m_Tools.WritePrivateProfileStringEx("Distance", "moveAng", m_theGbl.m_MotionMotor.UAngle.ToString(), strFile);
        }

        private void tbxDistance_Leave(object sender, EventArgs e)
        {
            correctValue = false;
            bool isValidNumber = Regex.IsMatch(tbxAngle.Text, @"^[-+]?\d*(\.\d+)?$");

            if (isValidNumber)
            {
                try
                {
                    m_theGbl.m_MotionMotor.XYZDistance = Convert.ToDouble(tbxDistance.Text.Trim());
                }
                catch (Exception)
                {
                    MessageBox.Show("输入的内容不正确，请重新输入");
                    correctValue = true;
                    tbxDistance.Text = "";
                    tbxDistance.Focus();
                }
            }
            else
            {
                MessageBox.Show("输入的内容不正确，请重新输入");
                correctValue = true;
                tbxDistance.Text = "";
                tbxDistance.Focus();
            }

            //配置文件路径
            string str = System.Environment.CurrentDirectory + "\\";
            string strFile = str + "data\\MoveParams.ini";
            m_Tools.CreateAllDirectory(strFile);

            m_theGbl.m_Tools.WritePrivateProfileStringEx("Distance", "moveDis", m_theGbl.m_MotionMotor.XYZDistance.ToString(), strFile);
        }

        private void btnStop_Click_1(object sender, EventArgs e)
        {
            m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X);
            m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y);
            m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Z);
            m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U);
        }

     
    }
}
