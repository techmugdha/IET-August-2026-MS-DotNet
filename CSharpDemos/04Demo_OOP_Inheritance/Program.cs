namespace _04Demo_OOP_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DerivedClass dObj = new DerivedClass();
            dObj.Show();
            dObj.Greet("Bob");

            BaseClass bObj = new DerivedClass();
            bObj.Show();
            bObj.Greet("Hugh Jackman");
        }
    }

    public class BaseClass
    {
        // DRY Principle : Do Not Repeat Yourself Principle
        public void Show()
        {
            Console.WriteLine("Show method from Base CLass");
        }
        public virtual void Greet(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }
        public virtual void Foo()
        {
            Console.WriteLine("Foo from Base Class");
        }
    }
    public class DerivedClass : BaseClass
    {
        // Shadowing : to avoid warning from compiler
        public new void Show()
        {
            Console.WriteLine("Show method from Derived CLass");
        }
        public override void Greet(string name)
        {
            Console.WriteLine($"Hi there!, How are you {name}?");
        }

        public override void Foo()
        {
            Console.WriteLine("Foo from Derived class");
        }
    }
}
