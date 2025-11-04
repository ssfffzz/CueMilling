using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 解析 GCode
/// </summary>
public class MotionCommand
{
    public int GCode { get; set; }
    public double? X { get; set; }
    public double? Y { get; set; }
    public double? Z { get; set; }
    public double? B { get; set; }
    public double? A { get; set; }
    public double? FeedRate { get; set; }

    public MotionCommand(int gCode, double? x = null, double? y = null, double? z = null, double? b = null, double? a = null, double? feedRate = null)
    {
        GCode = gCode;
        X = x;
        Y = y;
        Z = z;
        B = b;
        A = a;
        FeedRate = feedRate;
    }
}

