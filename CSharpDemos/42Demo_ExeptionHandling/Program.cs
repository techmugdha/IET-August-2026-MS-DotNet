using System.Drawing;

namespace _42Demo_ExeptionHandling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter First Number: ");
                int n1 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter Second Number: ");
                int n2 = Convert.ToInt32(Console.ReadLine());

                if (n2 == 0)
                {
                    throw new MyCustomException("Are bhai.. n2 = Zero nahi rakhana tha!!");
                }

                int result = n1 / n2;

                Console.WriteLine($"{n1} / {n2} = {result}");
            }
            catch (DivideByZeroException ex)
            {
                //FileNotFoundException
                //IndexOutOfRangeException
                Console.WriteLine(ex.Message);
            }
            catch (MyCustomException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Always runs at the end");
            }
        }
    }

    public class MyCustomException : Exception
    {
        public MyCustomException(string message):base(message)
        {

        }
    }
}
