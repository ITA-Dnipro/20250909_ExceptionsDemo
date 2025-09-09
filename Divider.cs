using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250909_ExceptionsDemo
{
    public class Divider
    {
        public static int Div(int first, int second)
        {
            int res1 = 0;

            try
            {
                res1 = first / second;                
            }
            catch (DivideByZeroException ex)
            {
                // 1) system exceptions
                // throw new ArgumentException("Wrong operation!", ex);
                // 2) user exception
                //throw new DividerException();
                throw new DividerException("Error!!!", ex);
            }

            return res1;
        }
    }
}
