using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 球杆雕铣机
{
    public class AlmInfo
    {
        //报警信息
        public struct AlarmInfo
        {
            public string alarmstring;
            public string timestring;

            //构造函数
            public AlarmInfo(string Msg, string Times)
            {
                alarmstring = Msg;   //报警
                timestring = Times;
            }
        }

        public List<AlarmInfo> alarmlist = new List<AlarmInfo>();   //实例化一个列表对象alarmlist 
    }
}
