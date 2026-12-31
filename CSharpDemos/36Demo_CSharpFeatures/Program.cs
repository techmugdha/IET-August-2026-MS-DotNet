using Microsoft.VisualBasic;
using System.Collections;

namespace _36Demo_CSharpFeatures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Anonymous Types

            ////Emp emp = new Emp() { Id = 1, Name = "Hugh Jackman", Address = "NYC" };
            ////Console.WriteLine(emp.GetType().ToString());

            ////var v1 = new Emp() { Id = 1, Name = "Hugh Jackman", Address = "NYC" };
            ////Console.WriteLine(v1.GetType().ToString());

            ////var v2 = new Emp() { Id = 1, Address = "NYC" };
            ////Console.WriteLine(v2.GetType().ToString());

            //// Auto-Properties, Object Initializer and ANonymous Type, Implicit Type
            //var v3 = new { Id = 1, Name = "Hugh Jackman", Address = "NYC" };
            //Console.WriteLine(v3.GetType().ToString());

            //var v4 = new { Id = 2, Name = "Tom Holland", Address = "USA" };
            //Console.WriteLine(v4.GetType().ToString());

            //var v5 = new { Id = 2,  Address = "USA", Name = "Tom Holland" };
            //Console.WriteLine(v5.GetType().ToString());

            //var v6 = new { Id = 2, Address = 23.33, Name = "Tom Holland" };
            //Console.WriteLine(v6.GetType().ToString());
            //Console.WriteLine($"{v6.Name}");

            //var v7 = new { isActive = true};
            //Console.WriteLine(v7.GetType().ToString());
            //Console.WriteLine($"{v7.isActive}");

            #endregion

            #region Iterator/ Custom Collections

            ////ArrayList arr = new ArrayList() { 10, 20, 30 };
            ////arr.Add(40);
            //////arr.Count = 4;

            ////foreach (var item in arr)
            ////{
            ////    if (item is int)
            ////    {
            ////        Console.WriteLine(item);
            ////    }
            ////}
            //---------------------------------------
            ////MyCustomCollection obj = new MyCustomCollection();
            ////obj.Add("Thu");

            ////foreach (var item in obj)// GetEnumerator() -> for loop
            ////{
            ////    Console.WriteLine(item);
            ////}
            ////// Indexer : this[object val];
            /////
            //---------------------------------------
            //MyClass<int> myclass = new MyClass<int>();
            //myclass.Add(10);
            //myclass.Add(20);
            //myclass.Add(30);

            //foreach (var item in myclass)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            int[] arr = new int[] { 1, 2, 3, 4, 5 };
            Console.WriteLine($"Max : {arr.Max()}"); // Max(arr)
            Console.WriteLine($"Sum : {arr.Sum()}");// Sum(arr)

            //Demo demo = new Demo();
            //lst.ConvertToList();
            //List<int> lst = demo.ConvertToList(arr);
            //Console.WriteLine($"Max : {lst.Max()}");// Max(lst)
            //Console.WriteLine($"Sum : {lst.Sum()}");// Sum(lst)

            // Demo.ConvertToList(arr)
            List<int> lst = arr.ConvertToList();
            foreach (var item in lst)
            {
                Console.WriteLine(item);
            }


            string str = "a@b.com";
            //Demo.CheckForValidEmail(str, 10);
            bool result = str.CheckForValidEmail(10);
           
           //bool result = demo.CheckForValidEmail(str);
           // bool result2 = Demo.CheckForValidEmail(str);
            Console.WriteLine(result);
           
        }
    }

    public class Emp
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public void EmpDetails()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
        }
    }

    public class MyCustomCollection : IEnumerable
    {
        private List<string> days = new List<string> { "Mon", "Tue", "Wed" };
        //public int MyCount { get { return days.Count; } }
        //public List<string> Days
        //{
        //    get { return days; }
        //}

        public void Add(string str)
        {
            days.Add(str);
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i < days.Count; i++)// 0, 1, 2
            {
                yield return days[i];
            }
        }
    }

    public class MyClass<T> : IEnumerable<T>
    {
        List<T> lst = new List<T>();
        public void Add(T val)
        {
            lst.Add(val);
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < lst.Count; i++)
            {
                yield return lst[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public static class Demo
    {
        public static bool CheckForValidEmail(this string email, int x)
        {
            Console.WriteLine(x);
            return email.Contains("@");
        }
        public static List<int> ConvertToList(this int[] arr)
        {
            List<int> lst = new List<int>();
            for (int i = 0; i < arr.Length; i++)
            {
                lst.Add(arr[i]);
            }

            return lst;
        }
    }
}
