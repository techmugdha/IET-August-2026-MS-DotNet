
using _02Demo_DotNetCoreTemplate.Logics;

namespace _02Demo_DotNetCoreTemplate
{
    // UI Logic
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Emp emp1 = new Emp();
            emp1.Show();

            MyClass obj = new MyClass();
        }
    }

    public class MyClass
    { }
}
