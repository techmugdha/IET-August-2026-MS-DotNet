namespace _13Demo_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region IDrink interface
            //Console.WriteLine("1. Cold, 2. Hot");
            //int ch = Convert.ToInt32(Console.ReadLine());
            //IDrink obj = null;
            //if (ch == 1)
            //{
            //    obj = new ColdDrink();
            //}
            //else
            //{
            //    obj = new HotDrink();
            //}

            //obj.GetDrink(); 
            #endregion

            #region Implicit way of Implementation
            //CMath cmath = new CMath();
            //Console.WriteLine($"Add = {cmath.Add(2,3)}, Sub = {cmath.Sub(30,5)}, Mult = {cmath.Mult(2,3)}"); 
            #endregion

            ILogger obj = new CMath();
            obj.Log("hello");

            CMath cmath = new CMath();
            

            IX xObj = new CMath();
            Console.WriteLine($"Add = {xObj.Add(2,3)}, Sub = {xObj.Sub(30,5)}");

            IY yObj = new CMath();
            Console.WriteLine($"Add = {yObj.Add(2, 3)}, Mult = {yObj.Mult(30, 5)}");
        }
    }

    public interface ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"ILooger : Log - {message}");
        }
    }
    public interface IX
    {
        int Add(int x, int y);
        int Sub(int x, int y);
    }
    public interface IY
    {
        int Add(int x, int y);
        int Mult(int x, int y);
    }

    #region Implicit way of Implementation 
    //public class CMath : IX, IY
    //{
    //    public int Add(int x, int y)
    //    {
    //        return x + y;
    //    }

    //    public int Mult(int x, int y)
    //    {
    //        return x * y;
    //    }

    //    public int Sub(int x, int y)
    //    {
    //        return x - y;
    //    }
    //} 
    #endregion

    public class CMath : IX, IY, ILogger
    {
        int IY.Add(int x, int y)
        {
            return x + y + 100;
        }

        int IX.Add(int x, int y)
        {
            return x + y;
        }

        int IY.Mult(int x, int y)
        {
            return x * y;
        }

        int IX.Sub(int x, int y)
        {
            return x - y;
        }
        void ILogger.Log(string message)
        {
            Console.WriteLine($"CMath : Log - {message}");
        }
    }

    public interface IDrink
    {
        void GetDrink();
    }

    public class ColdDrink : IDrink
    {
        // Implicit Way
        public void GetDrink()
        {
            Console.WriteLine("Enjoy your cold coffee..");
        }
    }

    public class HotDrink : IDrink
    {
        // Implicit Way
        public void GetDrink()
        {
            Console.WriteLine("Enjoy your Tea..");
        }
    }
}
