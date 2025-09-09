using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20250909_ExceptionsDemo
{
    public class DividerException: Exception
    {
        public DividerException()
            : base("Wrong Argument!!")
        {
        }

        public DividerException(string? message)
            : base(message)
        { 
        }

        public DividerException(string? message, Exception? innerException)
            : base(message, innerException)
        {

        }
    }
}
