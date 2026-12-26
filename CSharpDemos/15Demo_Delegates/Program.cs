namespace _15Demo_Delegates
{
    // Delegate - Type safe function/method pointer
    public delegate void MyDelegate();
    public delegate void MyDelegate2(string nm);

    public delegate void MyDel3(int id);
    internal class Program
    {
        //public delegate void MyDel(bool abcd);
        static void Main(string[] args)
        {
            //Show();

            MyDelegate delObj = new MyDelegate(Show);
            //delObj.Invoke();

            MyDelegate del2 = new MyDelegate(Hi);
            //del2.Invoke();

            MyDelegate2 del3 = new MyDelegate2(Greet);
            //Console.WriteLine("Enter name: ");
            //string name = Console.ReadLine();

            //del3.Invoke(name);
            //del3(name);

            MyClass obj = new MyClass();

            MyDelegate del5 = new MyDelegate(obj.Display);
            //del5();

            MyDelegate del6 = new MyDelegate(MyClass.Welcome);
            //del6();

            MyDel3 del = new MyDel3(obj.Foo);
            del(1234);
        }
        static void Show()
        {
            Console.WriteLine("Hello");
        }
        static void Hi()
        {
            Console.WriteLine("Hi");
        }
        static void Greet(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }
    }
    
    public class MyClass
    {
        public void Display()
        {
            Console.WriteLine("Display");
        }

        public void Foo(int id)
        {
            Console.WriteLine($"Foo: id : {id}");
        }
        public static void Welcome()
        {
            Console.WriteLine("Welcome");
        }
    }
}
