namespace _20DEmo_Generic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CMath cmath = new CMath();

            #region old demo
            //int p = 10, q = 20;
            //Console.WriteLine($"Before Swapping : P = {p}, Q = {q}");
            //cmath.Swap(ref p, ref q);
            //Console.WriteLine($"After Swapping : P = {p}, Q = {q}");

            //string s1 = "Hello", s2= "Bye";
            //Console.WriteLine($"Before Swapping : S1 = {s1}, S2 = {s2}");
            //cmath.Swap(ref s1, ref s2);
            //Console.WriteLine($"After Swapping : S1 = {s1}, S2 = {s2}"); 
            #endregion

            #region Generic and Pass byb Reference
            //int p = 10, q = 20;
            //Console.WriteLine($"Before Swapping : P = {p}, Q = {q}");

            //cmath.Swap<int>(ref p, ref q);

            //Console.WriteLine($"After Swapping : P = {p}, Q = {q}");

            //string s1 = "Hello", s2 = "Bye";
            //Console.WriteLine($"Before Swapping : S1 = {s1}, S2 = {s2}");

            //cmath.Swap<string>(ref s1, ref s2);

            //Console.WriteLine($"After Swapping : S1 = {s1}, S2 = {s2}"); 
            #endregion

            #region Dynamic Type demo
            //int n1 = 20, n2 = 10;
            //int sum = cmath.Add<int>(n1,n2);
            //Console.WriteLine($"Sum = {sum}");

            //double n11 = 20.2, n21 = 10.2;
            //double sum1 = cmath.Add<double>(n11, n21);
            //Console.WriteLine($"Double / Sum = {sum1}"); 
            #endregion

            #region in and out keywords
            //double r = 5, area = 0, circumference = 0;
            //cmath.Calculate(in r, out area, out circumference);
            //Console.WriteLine($"With radius {r}, Area = {area}, Circumference = {circumference} "); 
            #endregion

            #region Tuples collection
            //string name = "Hugh/Jackman";
            //var (fnm, lnm) = cmath.GetName(name);
            //Console.WriteLine($"Hello, {fnm} {lnm} !"); 
            #endregion

            #region Params keyword demo
            ////string[] nm = new string[] { "Tom", "JAck"};
            ////cmath.GreetPlayers(nm);
            //cmath.GreetPlayers(10,"Tom");
            //cmath.GreetPlayers(20,"Tom", "Jack");
            //cmath.GreetPlayers(30,"Tom", "Jack", "David");


            #endregion
        }
    }
    public class CMath // Non - Genenric Class
    {
        // Generic Method
        public void Swap<T>(ref T x, ref T y)
        {
            T temp;
            temp = x;
            x = y;
            y = temp;
        }

        // dynamic keyword
        public T Add<T>(T x, T y)
        {
            dynamic x1 = x;
            dynamic y1 = y;
            //T sum = x + y;
            return x1 + y1;
        }

        // out and in keyword
        public void Calculate(in double radius, out double area, out double circumference)
        {
            area = 3.14 * radius * radius;
            circumference = 2 * 3.14 * radius;
        }

        // Tuples - collection
        // If you want to return multiple elements from a method we use Tuple syntax
        // Please note: it is used only for limited no of. parameters
        //public string[] GetName(string fullname)
        public (string fnm, string lnm) GetName(string fullname)
        {
            string[] names = fullname.Split("/");
            string firstNAme = names[0];
            string lastNAme = names[1];
            return (firstNAme, lastNAme);

            //return names;
        }

        public void GreetPlayers(int x, params string[] player_names)
        {
            Console.WriteLine($"X = {x}");
            for (int i = 0; i < player_names.Length; i++)
            {
                Console.WriteLine($"Hello, {player_names[i]} !");
            }
        }


        #region old code
        //public void Swap(ref string x, ref string y)
        //{
        //    string temp;
        //    temp = x;
        //    x = y;
        //    y = temp;
        //}
        //public void Swap(ref double x, ref double y)
        //{
        //    double temp;
        //    temp = x;
        //    x = y;
        //    y = temp;
        //} 
        #endregion
    }
}
