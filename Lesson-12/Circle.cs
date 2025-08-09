using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_12
{
    static class Circle
    {
        static public double GetLengs(double r)
        {
            return 2 * Math.PI * r;
        }
        static public double GetSquare(double r)
        {
            return 2 * Math.PI * r * r;
        }
        public static bool CircleInclude(double radius = 0, double x0 = 0, double y0 = 0, double x = 0, double y = 0)
        {
            bool xtr = false;
            bool incl = false;
            bool ytr = false;

            if (x - x0 <= radius)
            {
                xtr = true;
            }
            if (y - y0 < radius)
            {
                ytr = true;
            }
            if (xtr == true && ytr == true)
            {
                incl = true;
                return incl;
            }
            else
            {
                incl = false;
                return incl;
            }
        }
    }
}
