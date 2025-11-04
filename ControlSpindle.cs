using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 球杆雕铣机
{
    public class ControlSpindle
    {
        public int M { get; set; }
        public int? S { get; set; }
        
        public ControlSpindle(int m, int? s = 0)
        {
            M = m;
            S = s;
         
        }

    }
}
