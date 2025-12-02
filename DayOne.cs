using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AoCCS.DayOne
{
    public class DayOne
    {
        int MAX = 100;
        // if true is Left so it is minus
        public (bool, int) FindAngle(string str)
        {
            return (str.StartsWith("L"), int.Parse(str.Substring(1)));
        }

        public (int warpValue, int warpCount) Wrap(int current, int value)
        {

            int raw = current + value;

            int WarpCount = Math.Abs((int)Math.Floor((double)raw / (MAX+1)));
            
            int wraped = ((raw%MAX)+MAX)%MAX;
            Console.WriteLine(WarpCount + "\t"+ wraped +"\t"+raw+ "\t" + current + "+" + value);
            //if (wraped == 0) WarpCount++;

            return (wraped, 0);
            //return (wraped, WarpCount);
        }

    }
}
