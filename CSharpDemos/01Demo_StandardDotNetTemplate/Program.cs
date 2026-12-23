using System; // Using keywords resolves namespaces.
using _01Demo_StandardDotNetTemplate.Logics;

namespace _01Demo_StandardDotNetTemplate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            //System.Console.WriteLine("Hello World!");
            Console.ReadLine();
            //_01Demo_StandardDotNetTemplate.Logics.Emp obj = new _01Demo_StandardDotNetTemplate.Logics.Emp();

            Emp obj = new Emp();
            obj.Greet();
            Emp obj2 = new Emp();
            obj2.Greet();
        }
    }
}
