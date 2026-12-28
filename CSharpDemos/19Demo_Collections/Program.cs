using System.Collections;

namespace _19Demo_Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region int[] demo
            //int[] numbers = new int[3];
            //numbers[0] = 10;
            //numbers[1] = 20;
            //numbers[2] = 30;

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i].ToString());
            //}
            #endregion

            #region string [] 
            //string[] names = new string[4];
            //names[0] = "Tom";
            //names[1] = "John";
            //names[2] = "Alice";
            //names[3] = "David";
            //for (int i = 0; i < names.Length; i++)
            //{
            //    Console.WriteLine(names[i]);
            //} 
            #endregion

            Emp emp = new Emp();
            emp.Id = 11;
            emp.Name = "Hugh Jackman";
            emp.Address = "NYC";

            Books book = new Books();
            book.Author = "Amish";
            book.Title = "Immortals of Meluha";

            #region object [] 
            //object[] objArr = new object[6];
            //objArr[0] = 1234; // Boxing
            //objArr[1] = "something"; // Type - casting
            //objArr[2] = true; // Boxing
            //objArr[3] = emp; // Type - casting
            //objArr[4] = book; // Type - casting
            //objArr[5] = 23.3456; // Boxing

            //// Boxing: Converting values types into reference types
            //// Type-casting: converting reference to reference types.
            //// Unboxing: Converting reference types agian back to value types.

            //for (int i = 0; i < objArr.Length; i++)
            //{
            //    object obj = objArr[i];

            //    //if (obj.GetType().ToString() == "System.Int32")
            //    if(obj is int)
            //    {
            //        // Unboxing
            //        int x = Convert.ToInt32(obj);
            //        Console.WriteLine(x);
            //    }
            //    //if (obj.GetType().ToString() == "System.Boolean")
            //    if(obj is bool)
            //    {
            //        // Unboxing
            //        bool b = Convert.ToBoolean(obj);
            //        Console.WriteLine(b);
            //    }
            //    //if (obj.GetType().ToString() == "System.Double")
            //    if(obj is double)
            //    {
            //        // Unboxing
            //        double d = Convert.ToDouble(obj);
            //        Console.WriteLine(d);
            //    }
            //    //if (obj.GetType().ToString() == "System.String")
            //    if(obj is string)
            //    {
            //        // Type - casting
            //        //string str = obj.ToString();
            //        string str = Convert.ToString(obj);
            //        Console.WriteLine(str);
            //    }

            //    //if (obj.GetType().ToString() == "_19Demo_Collections.Emp")
            //    if (obj is Emp)
            //    {
            //        // Type - casting
            //        Emp e = obj as Emp;
            //        e.GetEmpDetails();
            //    }
            //    //if (obj.GetType().ToString() == "_19Demo_Collections.Books")
            //    if(obj is Books)
            //    {
            //        // Type - casting
            //        Books bk = obj as Books;
            //        bk.GetBookDetails();
            //    }
            //} 
            #endregion

            // Array size is fixed : thats why we have collections
            // Non - Generic collections means : internally everything is getting saved in object format.

            #region ArrayList class 
            //ArrayList arr = new ArrayList();
            //arr.Add(100); // Boxing
            //arr.Add(23.45); // Boxing
            //arr.Add(true); // Boxing
            //arr.Add(emp); // Type- casting
            //arr.Add(book); // Type- casting

            //for (int i = 0; i < arr.Count; i++)
            //{
            //    if (arr[i] is int)
            //    {
            //        // Unboxing
            //        int x = Convert.ToInt32(arr[i]);
            //        Console.WriteLine(x);
            //    }
            //    if (arr[i] is double)
            //    {
            //        // unboxing
            //        double d = Convert.ToDouble(arr[i]);
            //        Console.WriteLine(d);
            //    }
            //    if (arr[i] is bool)
            //    {
            //        // unboxing
            //        bool b = Convert.ToBoolean(arr[i]);
            //        Console.WriteLine(b);
            //    }
            //    if (arr[i] is Emp)
            //    {
            //        Emp e = arr[i] as Emp;
            //        e.GetEmpDetails();
            //    }
            //    if (arr[i] is Books)
            //    {
            //        Books bk = arr[i] as Books;
            //        bk.GetBookDetails();
            //    }
            //} 
            #endregion

            #region Stack and Queue : Non -Generic Collections
            //Stack st = new Stack();
            //st.Push(10);
            //st.Push(20);
            //st.Push(30);
            //st.Push(40);

            //int length = st.Count;

            //for (int i = 0; i < length; i++)
            //{
            //    Console.WriteLine(st.Pop());
            //}
            //Console.WriteLine("-----------------------");
            //Queue qu = new Queue();
            //qu.Enqueue(10);
            //qu.Enqueue(20);
            //qu.Enqueue(30);

            //int len = qu.Count;
            //for (int i = 0; i < len; i++)
            //{
            //    Console.WriteLine(qu.Dequeue());
            //} 
            #endregion

            // objectKey and objectValue
            #region Hashtable
            //Hashtable ht = new Hashtable();
            //ht.Add(1, 10);
            //ht.Add(2, 20);
            //ht.Add(3, 30);
            //ht.Add(4, 40);
            //ht.Add(5, 50);
            //ht.Add(6, 60);
            //ht[4] = 55;

            ////for (int i = 0; i < ht.Count; i++)
            ////{
            ////    Console.WriteLine(ht[i]);
            ////}
            //foreach (var key in ht.Keys)
            //{
            //    Console.WriteLine($"Key = {key}, Value: {ht[key]}");
            //}

            ////foreach (var val in ht.Values)
            ////{
            ////    Console.WriteLine(val);
            ////} 
            #endregion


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

        public void GetEmpDetails()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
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
