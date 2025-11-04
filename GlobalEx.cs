using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Zazaniao;
using 球杆雕铣机;
//using System.Collections.Generic;
using Sunny.UI;
using System.Dynamic;
using VBT_Motion;


namespace Assemble
{
    //1.1.1 全局类：单例模式

    public class GlobalEx
    {
        //启动与停止
        public static bool starOrstop = false;
        private static readonly object locker = new object();
        private static  GlobalEx m_Instance;
        private GlobalEx()
        {
            
        }

        public static GlobalEx GetInstance()
        {
            if (m_Instance == null)
            {
                lock (locker)
                {
                    if (m_Instance == null)
                    {
                        m_Instance = new GlobalEx();
                    }
                }
            }
            return m_Instance;
        }

        #region 1.1.3 定义运动控制卡对象
        public MotionEx m_MotionMotor = new MotionEx();
        #endregion;

        #region 1.1.5 用户工具类        
        public Tools m_Tools = new Tools();
        public RunMode m_RunMode = new RunMode();
        public PlateStation m_PlateStation;//这里直接new我们后面写运动方法后，会导致内存溢出
        public GCodeExecutor gCodeExecutor;
        //public RunFlag m_RunFlag = new RunFlag();     
        public User m_User;
        public AlmInfo m_AlmInfo = new AlmInfo();
        public OpenFormDelegate openFormDelegate = null;      
        public GlobalExDelegate globalExDelegate  = null;
        
        #endregion

        #region 1.6.1.2 设置吸气输出
        public void SetInhale(bool bOpen)
        {
            //       m_MotionMotor.m_bStop = !bOpen;
            //m_MotionMotor.SetOutput(m_MotionMotor.m_nOut_Inhale, bOpen);
        }
        #endregion

        #region 1.6.2.2 设置LED光源输出
        public void SetLED(bool bOpen)
        {
            //       m_MotionMotor.m_bStop = !bOpen;
            //m_MotionMotor.SetOutput(m_MotionMotor.m_nOut_LED, bOpen);
        }
        #endregion

        #region 1.6.3.2 设置激光输出
        public void SetLaser(bool bOpen)
        {
            //    m_MotionMotor.m_bStop = !bOpen;
            //m_MotionMotor.SetOutput(m_MotionMotor.m_nOut_Laser, bOpen);
        }


        public void Set3D(bool bOpen)
        {
            //    m_MotionMotor.m_bStop = !bOpen;
            //m_MotionMotor.SetOutput(5, bOpen);
        }

        #endregion
        
    }




    //match = Regex.Match(line.Trim(), "Y(-?\\d+\\.?\\d*)");
    /*1.^和 $：这两个符号分别表示字符串的开始和结束。它们确保整个正则表达式匹配的是一整行，而不是行中的某个部分。
      2.(?: ... )?：这是一个非捕获组（因为使用了 ?:），并且它是可选的（因为后面跟了一个 ?）。这意味着这个组里的内容可以出现，也可以不出现，但如果出现，它会按照组内的模式进行匹配。
           3.G(\d +)：这部分匹配以G开头的字符串，后面跟着一个或多个数字（\d + 表示一个或多个数字字符）。圆括号()表示这是一个捕获组，它会捕获匹配到的内容，以便后续引用或提取。在这个例子中，它捕获的是G代码指令号（如G0、G1等）。
           4.(?:\s + (?: X(-?\d +\.?\d *)) ?：这部分是一个可选的非捕获组，它匹配一个或多个空白字符（\s +），后面跟着一个可选的X参数。X参数由一个可选的负号（-?），一个或多个数字（\d +），以及一个可选的小数点和小数部分（\.?\d *）组成。整个X参数部分被另一个非捕获组包围，并且这个非捕获组是可选的（因为后面跟了一个 ?）。
           5.同样的模式被用于匹配Y、Z和F参数，每个参数都是可选的，并且遵循相同的格式（可选的负号，数字，可选的小数点和小数部分）。
           6.内部的非捕获组（如(?:X(-?\d +\.?\d *)) ?）通过嵌套的方式，允许每个参数在出现时按照指定的格式进行匹配，但如果不出现，则不会影响整个表达式的匹配。*/
}




