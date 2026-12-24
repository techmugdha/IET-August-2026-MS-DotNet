namespace _12Demo_Sealed
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp emp = new Emp("Hugh", "Jackman","Sales");
            emp.Display();
        }
    }
    public class Person
    {
        public string fnm;
        public string lnm;

        public Person()
        {

        }
        public Person(string f, string l)
        {
            fnm = f;
            lnm = l;
        }
        public virtual void Display()
        {
            Console.WriteLine($"{fnm} {lnm}");
        }
    }

    public class Emp : Person
    {
        public string Dept;

        // ctor mapping / chaining
        public Emp(string fn, string ln, string dp):base(fn,ln)
        {
            Dept = dp;
        }
        public override void Display()
        {
            Console.WriteLine($"{fnm} {lnm} belongs to {Dept}");
        }
    }

    //public sealed class Demo// class level we have stopped inheritance
    public class Demo
    {
        public virtual void Show()
        {
            Console.WriteLine("Demo class Show Method");
        }
    }

    public class ExtendedDemo : Demo
    {
        // Selaed method syntax : can only be applied over overriden methods
        public sealed override void Show()
        {
            Console.WriteLine("ExtendedDemo class Show Method");
        }
    }
    public class Test : ExtendedDemo
    {
        
    }
}
