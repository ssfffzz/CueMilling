using Assemble;
using csLTDMC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Zazaniao;

namespace 球杆雕铣机
{
    public class PlateStation
    {
        GlobalEx m_theGbl;
        Tools m_Tools;
        public bool plateHomed = false;//模组回原点完成标志位
        public bool plateAutoStart = false; //自动启动标志
        public bool plateManualStop = false;//手动停止标志
        public bool plateAutoPause = false; //自动暂停标志
        

        public PlateStation(GlobalEx gblEx, Tools tools)
        {

            m_theGbl = gblEx;
            m_Tools = tools;
        }

        //轴复位程序
        public void BackHome()
        {
            while (true)
            {
                ushort state;
                //Z轴先到安全位置
                m_theGbl.m_MotionMotor.AbsMove(m_theGbl.m_MotionMotor.m_nAxis_Z, 40);
                m_theGbl.m_MotionMotor.WaitStop(m_theGbl.m_MotionMotor.m_nAxis_Z);

                m_theGbl.m_MotionMotor.BackHome(m_theGbl.m_MotionMotor.m_nAxis_X);
                m_theGbl.m_MotionMotor.BackHome(m_theGbl.m_MotionMotor.m_nAxis_Y);
                m_theGbl.m_MotionMotor.BackHome(m_theGbl.m_MotionMotor.m_nAxis_U);
                while (LTDMC.dmc_check_done(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X) == 0 || LTDMC.dmc_check_done(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y) == 0 || LTDMC.dmc_check_done(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U) == 0)// 判断轴运动状态，等待回零运动完成
                {
                    Application.DoEvents();
                    if (m_theGbl.m_PlateStation.plateManualStop)
                    {
                        m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X);
                        m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y);
                        m_theGbl.m_MotionMotor.StopAxis(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U);
                        m_theGbl.m_PlateStation.plateManualStop = false;
                        return;
                    }
                }
                state = 0;
                LTDMC.dmc_get_home_result(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X, ref state);//判断回零是否正常完成。
                LTDMC.dmc_get_home_result(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y, ref state);//判断回零是否正常完成。
                LTDMC.dmc_get_home_result(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U, ref state);//判断回零是否正常完成。
                if (state == 1) //回零正常完成
                {
                    LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_X, 0);//位置清零
                    LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_Y, 0);//位置清零
                    LTDMC.dmc_set_position_unit(m_theGbl.m_MotionMotor.usCardNum, m_theGbl.m_MotionMotor.m_nAxis_U, 0);//位置清零
                }
                m_theGbl.m_PlateStation.plateHomed = true;
                return;
            }
        }
    }
}
