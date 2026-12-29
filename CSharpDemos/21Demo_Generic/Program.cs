namespace _21Demo_Generic
{
    //public delegate void MyDelegate<T>(T x);
    //public delegate T3 Mydelegate2<T1, T2, T3, T4>(T1 x1,T2 x2, T3 x3, T4 x4);
    //public delegate void Mydelegate3<in T1, in T2, in T3, out TResult>(in T1 x1, in T2 x2, in T3 x3, out TResult x4);

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Positional/Keyword/Default args
            //Demo demo = new Demo();

            //// Positional arguments : position starts from index 0/Zero
            //demo.Greet("Hugh", "Jackman", "NYC");

            //// Default / Optional argument
            //demo.Greet("Hugh", "Jackman");

            //// Keyword arguments
            //demo.Greet(city:"Mumbai",lnm:"Jackman", fnm:"Hugh"); 
            #endregion

            #region Generic Delegates
            //MyDelegate<string> del1 = new MyDelegate<string>(demo.Show);
            //del1("Hugh Jackman");

            //Mydelegate2<int, string, bool, double> del2 = new Mydelegate2<int, string, bool, double>(demo.Display);
            //bool result = del2(11, "something", false, 23.45);
            //Console.WriteLine($"Result  = {result}"); 
            #endregion

            Emp emp1 = new Emp();
            emp1.Id = 11;
            emp1.Name = "Hugh Jackman";
            emp1.Address = "NYC";

            Emp emp2 = new Emp();
            emp2.Id = 12;
            emp2.Name = "Hugh Grant";
            emp2.Address = "New Jersey";

            Emp emp3 = new Emp();
            emp3.Id = 13;
            emp3.Name = "Tom Ellise";
            emp3.Address = "London";

            Books book1 = new Books();
            book1.Author = "Amish";
            book1.Title = "Immortals of Meluha";

            Books book2 = new Books();
            book2.Author = "Yashwant Kanetkar";
            book2.Title = "Let Us C++";

            //  Generic Collections: Strongly Typed Collection
            // List<T> : One-dimentional Collection

            #region List<int>
            //List<int> lstNumbers = new List<int>();
            //lstNumbers.Add(10);
            //lstNumbers.Add(20);
            //lstNumbers.Add(30);
            //lstNumbers.Add(40);
            //lstNumbers.Add(50);

            //for (int i = 0; i < lstNumbers.Count; i++)
            //{
            //    Console.WriteLine(lstNumbers[i].ToString());
            //} 
            #endregion

            #region List<Emp> 
            //List<Emp> emps = new List<Emp>();
            //emps.Add(emp1);
            //emps.Add(emp2);
            //emps.Add(emp3);

            //for (int i = 0; i < emps.Count; i++)
            //{
            //    emps[i].GetEmpDetails();
            //} 
            #endregion

            #region List<Books>
            //List<Books> allBooks = new List<Books>();
            //allBooks.Add(book1);
            //allBooks.Add(book2);

            //foreach (Books book in allBooks)
            //{
            //    book.GetBookDetails();
            //} 
            #endregion

            //Stack<int> st = new Stack<int>();
            //Queue<int> qu = new Queue<int>();

            Dictionary<int, Emp> dt = new Dictionary<int, Emp>();
            dt.Add(1, emp1);
            dt.Add(2, emp2);
            dt.Add(3, emp3);

            foreach (int key in dt.Keys)
            {
                Console.WriteLine($"Key : {key}");
                Emp e = dt[key];
                Console.WriteLine($"Value: {e.GetEmpDetails()}");
            }
        }
    }
    public class Demo
    {
        public void Show<T>(T arg)
        {
            Console.WriteLine($"Show: {arg}");
        }
        public R Display<P, Q, R, S>(P x, Q y, R n, S j)
        {
            Console.WriteLine($"{x} ,{y}, {j}");
            return n;
        }

        public void Greet(string fnm, string lnm, string city = "Pune")
        {
            Console.WriteLine($"Hello, {fnm} {lnm}, from {city}!!!");
        }
    }

    public class Emp
    {
        private int _Id;
        private string _Name;
        private string _Address;

        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }


        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }


        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }

        public string GetEmpDetails()
        {
            //Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
            return $"Id: {Id}, Name: {Name}, Address: {Address}";
        }
    }

    public class Books
    {
        private string _BookTitle;
        private string _BookAuthor;

        public string Author
        {
            get { return _BookAuthor; }
            set { _BookAuthor = value; }
        }


        public string Title
        {
            get { return _BookTitle; }
            set { _BookTitle = value; }
        }
        public void GetBookDetails()
        {
            Console.WriteLine($"Author: {Author}, Book Title: {Title}");
        }
    }
}
