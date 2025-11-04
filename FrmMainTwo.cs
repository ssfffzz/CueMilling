using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Assemble;
using csLTDMC;
using Modbus.Device;
using Sunny.UI;
using Zazaniao;

namespace 球杆雕铣机
{  
    public partial class FrmMainTwo : UIForm
    {
        public bool CHandler = false;
        public bool BState = false;
        //创建全局单例类
        private GlobalEx m_theGbl = GlobalEx.GetInstance();
        Tools m_Tools = GlobalEx.GetInstance().m_Tools;

        public FrmMainTwo()
        {
            InitializeComponent();
        }

        private void FrmMainTwo_Load(object sender, EventArgs e)
        {
          timer1.Start();
           
        }

        private void btnECatHardware_Click(object sender, EventArgs e)
        {
            RichTextState.Text = "";
            RichTextState.AppendText("请勿操作，总线卡硬件复位进行中……" + "\n");
            btnECatHardware.Enabled = false;
            btnECatSoftRe.Enabled = false;
            //Application.DoEvents();
            LTDMC.dmc_board_reset();//控制卡硬件复位函数
            LTDMC.dmc_board_close();//控制卡关闭函数

            for (int i = 0; i < 15; i++)//总线卡硬件复位耗时15s左右
            {
                Application.DoEvents();
                Thread.Sleep(1000);
            }

            LTDMC.dmc_board_init();//控制卡初始化函数
            RichTextState.AppendText("总线卡硬件复位完成,请确认总线状态");
            btnECatHardware.Enabled = true;
            btnECatSoftRe.Enabled = true;
            btnECatHardware.Focus();
        }

        private void btnECatSoftRe_Click(object sender, EventArgs e)
        {
            RichTextState.Text = "";
            RichTextState.AppendText("请勿操作，总线卡软件复位进行中……" + "\n");
            btnECatSoftRe.Enabled = false;
            btnECatHardware.Enabled = false;
            //Application.DoEvents();
            LTDMC.dmc_soft_reset(m_theGbl.m_MotionMotor.usCardNum);//总线卡热复位函数
            LTDMC.dmc_board_close();//控制卡关闭函数

            for (int i = 0; i < 15; i++)//总线卡软件复位耗时15s左右
            {
                Application.DoEvents();
                Thread.Sleep(1000);
            }
            LTDMC.dmc_board_init();//控制卡初始化函数
            RichTextState.AppendText("总线卡软件复位完成,请确认总线状态");
            btnECatHardware.Enabled = true;
            btnECatSoftRe.Enabled = true;
            btnECatSoftRe.Focus();
        }

        private void FrmMainTwo_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
        }

     
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                txtECatStateMachine.Text = m_theGbl.m_MotionMotor.BusState(ref BState);
                if (BState)
                    txtECatStateMachine.BackColor = Color.PaleGreen;
                else
                    txtECatStateMachine.BackColor = Color.Red;

                txtXStateMachine.Text = m_theGbl.m_MotionMotor.CommandHandlerShow(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X, ref CHandler);
                if (CHandler)
                    txtXStateMachine.BackColor = Color.PaleGreen;
                else
                    txtXStateMachine.BackColor = Color.Red;

                txtYStateMachine.Text = m_theGbl.m_MotionMotor.CommandHandlerShow(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y, ref CHandler);
                if (CHandler)
                    txtYStateMachine.BackColor = Color.PaleGreen;
                else
                    txtYStateMachine.BackColor = Color.Red;

                txtZStateMachine.Text = m_theGbl.m_MotionMotor.CommandHandlerShow(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Z, ref CHandler);
                if (CHandler)
                    txtZStateMachine.BackColor = Color.PaleGreen;
                else
                    txtZStateMachine.BackColor = Color.Red;

                txtUStateMachine.Text = m_theGbl.m_MotionMotor.CommandHandlerShow(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U, ref CHandler);
                if (CHandler)
                    txtUStateMachine.BackColor = Color.PaleGreen;
                else
                    txtUStateMachine.BackColor = Color.Red;
            }
            catch (Exception ex)
            {

            }
        }

        #region X Y Z U状态复位按钮
        private void XStateReset_Click(object sender, EventArgs e)
        {
            RichTextState.Text = "";
            RichTextState.AppendText("请勿操作，X轴复位进行中……" + "\n");
            XStateReset.Enabled = false;
            LTDMC.nmc_clear_axis_errcode(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X);//清除总线轴错误码
            for (int i = 0; i < 10; i++)//X轴复位耗时10s左右
            {
                Application.DoEvents();
                Thread.Sleep(1000);
            }
            
            RichTextState.AppendText("X轴复位完成,请确认X轴状态");
            XStateReset.Enabled = true;
            XStateReset.Focus();
        }

        private void YStateReset_Click(object sender, EventArgs e)
        {
            RichTextState.Text = "";
            RichTextState.AppendText("请勿操作，Y轴复位进行中……" + "\n");
            YStateReset.Enabled = false;
            LTDMC.nmc_clear_axis_errcode(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y);//清除总线轴错误码
            for (int i = 0; i < 10; i++)//Y轴复位耗时10s左右
            {
                Application.DoEvents();
                Thread.Sleep(1000);
            }

            RichTextState.AppendText("Y轴复位完成,请确认Y轴状态");
            YStateReset.Enabled = true;
            YStateReset.Focus();
        }

        private void ZStateReset_Click(object sender, EventArgs e)
        {
            RichTextState.Text = "";
            RichTextState.AppendText("请勿操作，Z轴复位进行中……" + "\n");
            ZStateReset.Enabled = false;
            LTDMC.nmc_clear_axis_errcode(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Z);//清除总线轴错误码
            for (int i = 0; i < 10; i++)//Z轴复位耗时10s左右
            {
                Application.DoEvents();
                Thread.Sleep(1000);
            }

            RichTextState.AppendText("Z轴复位完成,请确认Z轴状态");
            ZStateReset.Enabled = true;
            ZStateReset.Focus();
        }

        private void UStateReset_Click(object sender, EventArgs e)
        {
            RichTextState.Text = "";
            RichTextState.AppendText("请勿操作，U轴复位进行中……" + "\n");
            UStateReset.Enabled = false;
            LTDMC.nmc_clear_axis_errcode(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U);//清除总线轴错误码
            for (int i = 0; i < 10; i++)//U轴复位耗时10s左右
            {
                Application.DoEvents();
                Thread.Sleep(1000);
            }

            RichTextState.AppendText("U轴复位完成,请确认U轴状态");
            UStateReset.Enabled = true;
            UStateReset.Focus();
        }
        #endregion
    }
}
