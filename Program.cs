using System.Diagnostics;

namespace _20250909_ExceptionsDemo
{
    internal class Program
    {
        const int ITERATION_COUNT = 10 /* 1000 */;

        static void Main(string[] args)
        {


            int a = 10;
            int b = 0;

            Stopwatch sw1 = Stopwatch.StartNew();

            // 1
            for (int i = 0; i < ITERATION_COUNT; i++)
            {
                try
                {
                    int res1 = Div(a, b);

                    //Console.WriteLine($"res1 = {res1}");
                }
                catch (DivideByZeroException ex)
                {
                    //Console.WriteLine("Wrong operation!!!");
                }
            }

            sw1.Stop();
            Console.WriteLine($"Time with exceptions: {sw1.ElapsedMilliseconds}msec, {sw1.ElapsedTicks}ticks");

            Stopwatch sw2 = Stopwatch.StartNew();

            // 2
            for (int i = 0; i < ITERATION_COUNT; i++)
            {
                if (TryDiv(a, b, out int res2))
                {
                    //Console.WriteLine($"res2 = {res2}");
                }
                else
                {
                    //Console.WriteLine("Wrong operation!!!");
                }
            }

            sw2.Stop();
            Console.WriteLine($"Time without exceptions: {sw2.ElapsedMilliseconds}msec, {sw2.ElapsedTicks}ticks");


            try
            {
                int res4 = Divider.Div(a, b);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"\tInnerException: {ex.InnerException.Message}");
                }
            }
            catch (DividerException ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"\tInnerException: {ex.InnerException.Message}");
                }
            }
            catch (DivideByZeroException ex)
            {
            }
            catch (Exception)
            {

            }

            try
            {
                DoRecurs();
            }
            catch (StackOverflowException ex)
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine(ex);
            }
           
            Console.WriteLine("By! Press any key...");

            Console.ReadKey();
        }


        public static void DoRecurs()
        {
            DoRecurs();
        }


        public static int Div(int first, int second)
        { 
            return first / second;
        }

        public static bool TryDiv(int first, int second, out int result)
        {
            bool ok = second != 0;

            result = 0;

            if (ok) 
            {
                result = first / second;
            }

            return ok;
        }

    }
}
