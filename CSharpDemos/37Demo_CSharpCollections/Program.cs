using System.Net;
using System.Xml.Linq;

namespace _37Demo_CSharpCollections
{
    //public delegate bool MyDelegate(int x);
    internal class Program
    {
        static void Main(string[] args)
        {
            int no = 22;
            Demo demo = new Demo();

            #region  Normal Call : Check function
            //if (demo.Check(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is less than 10");
            //} 
            #endregion

            #region Call with MyDelegate
            ////MyDelegate del = new MyDelegate(demo.Check);
            //MyDelegate del = demo.Check;

            //if (del(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is less than 10");
            //}
            #endregion

            #region Call with delegate keyword for Anonymous Method

            //MyDelegate del = delegate (int x)
            //                    {
            //                        Console.WriteLine("Hello");
            //                        return x > 10;
            //                    };

            //if (del(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is less than 10");
            //}
            #endregion

            #region Lambda Expression / => goes to operator

            //MyDelegate del = (x) => x > 10;

            //if (del(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is less than 10");
            //}

            //MyDelegate delEven = (x) => x % 2 == 0;

            //if (delEven(no))
            //{
            //    Console.WriteLine($"{no} is even");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is odd");
            //}
            #endregion

            #region Predicate Delegate
            //Predicate<int> predicate3 = new Predicate<int>(demo.Check);

            //Predicate<int> predicate2 = delegate (int x)
            //                            {
            //                                return x % 2 == 0;
            //                            };
            //Predicate<int> predicate = (x) => x % 2 == 0;

            //if (predicate(no))
            //{
            //    Console.WriteLine($"{no} is even");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is odd");
            //}
            #endregion

            #region Action delegate

            //Action del = demo.Show;
            ////del.Invoke();

            //Action del2 = delegate ()
            //{
            //    Console.WriteLine("Hello");
            //    Console.WriteLine("Bye");
            //};

            ////del2();

            //Action del3 = () => demo.Show();
            ////del3();

            //Action<int, int> del4 = delegate (int x,int y)
            //{
            //    Console.WriteLine($"Add result = {x + y}");
            //};
            //del4(3, 4);

            #endregion

            #region Func<> delegate

            //Func<int, int> del1 = new Func<int, int>(demo.Square);
            ////int x = del1(2);
            ////Console.WriteLine(x);

            //Action<string> del2 = demo.Greet;
            ////del2("Hugh Jackman");

            //Func<int, bool> predicate_Even = (no) => no % 2 == 0;
            //bool iseven = predicate_Even(33);

            //Func<int, bool> predicate_Odd = (no) => no % 2 != 0;
            //bool isodd = predicate_Odd(33);

            //Console.WriteLine($"No: {33} is Even: {iseven}, Odd: {isodd}");

            #endregion

            List<Emp> allEmps = new List<Emp>() {
                new Emp(){Id = 11, Name = "Ramesh", Address="Pune" },
                new Emp(){Id = 12, Name = "Suresh", Address="Patana" },
                new Emp(){Id = 13, Name = "Jignesh", Address="Puri" },
                new Emp(){Id = 14, Name = "Prathamesh", Address="Mumbai" },
                new Emp(){Id = 15, Name = "Sarvesh", Address="Manali" },
                new Emp(){Id = 16, Name = "Ganesh", Address="Mandi" },
                new Emp(){Id = 17, Name = "Mahesh", Address="Kolhapur" },
                new Emp(){Id = 18, Name = "Dinesh", Address="Karad" },
                new Emp(){Id = 19, Name = "Dharmesh", Address="Solapur" },
                new Emp(){Id = 20, Name = "Nagesh", Address="Pune" },
                new Emp(){Id = 21, Name = "Bhavesh", Address="Panji" },
            };

            //Console.WriteLine("Enter city name: ");
            //string city = Console.ReadLine().ToLower();

            #region filtered Emp data using traditional functions and forEach loop
            //List<Emp> filteredEmp = new List<Emp>();

            //foreach (var emp in allEmps)
            //{
            //    if (emp.Address.ToLower().StartsWith(city))
            //    {
            //        filteredEmp.Add(emp);
            //    }
            //}
            //foreach (var e in filteredEmp)
            //{
            //    e.EmpDetails();
            //} 
            #endregion


            #region using Predicate<Emp>
            //Predicate<Emp> predicate = (emp) => emp.Address.ToLower().StartsWith(city);

            //List<Emp> filteredEmp = new List<Emp>();

            //foreach (var emp in allEmps)
            //{
            //    if (predicate(emp))
            //    {
            //        filteredEmp.Add(emp);
            //    }
            //}
            //foreach (var e in filteredEmp)
            //{
            //    e.EmpDetails();
            //} 
            #endregion

            #region MyWhere and MySelect
            //Func<Emp,bool> predicate = (emp) => emp.Address.ToLower().StartsWith(city)  ;

            ////Func<Emp, bool> predicate2 = (emp) => emp.Address.ToLower() == "pune";

            ////List<Emp> filteredEmp = allEmps.MyWhere(predicate);

            ////var filteredEmp2 = allEmps.MyWhere((emp)=> emp.Address.ToLower() == "pune");
            //// var data = filteredEmp2.MySelect();

            ////var filteredEmp2 = allEmps.MyWhere(predicate).MySelect();

            ////var filteredEmp2 = allEmps.Where(predicate).ToList();

            ////foreach (var e in filteredEmp2)
            ////{
            ////    e.EmpDetails();
            ////} 
            #endregion

            #region int[] , Where(), ToList() combination
            //int[] arr = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //var data = arr.Where(x => x % 2 == 0).ToList();

            //foreach (var item in data)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region LINQ : Language Integrated Query

            //var result = (from emp in allEmps
            //              select emp);

            //foreach (var emp in result)
            //{
            //    emp.EmpDetails();
            //}
            //---------------------------------------------------------
            // Delayed Exceution / LAzy Loading of LINQ Queries
            // LINQ Query Declaration
            //var fileteredEmpData = (from emp in allEmps
            //                        where emp.Address.ToLower().StartsWith(city)
            //                        select emp).ToList();

            //allEmps.Add(new Emp() { Id = 22, Name = "Mitesh", Address = "Pune" });

            ////var fileteredEmpData = allEmps.Where().Select()

            //// LINQ Query gets fired whenever you started using it
            //foreach (var emp in fileteredEmpData)
            //{
            //    emp.EmpDetails();
            //}

            #endregion

            #region LINQ : 

            //var result = (from emp in allEmps
            //              where emp.Address.ToLower().StartsWith(city)
            //              select new Holder() { HName = emp.Name, HAddress = emp.Address });

            //var result2 = (from emp in allEmps
            //               where emp.Address.ToLower().StartsWith(city)
            //               select new { HName = emp.Name, HId = emp.Id });

            //var result3 = (from emp in allEmps
            //               where emp.Address.ToLower().StartsWith(city)
            //               select new { HId = emp.Id , HName = emp.Name , HAddress = emp.Address});

            //var result4 = (from emp in allEmps
            //               where emp.Address.ToLower().StartsWith(city)
            //               select (emp.Name,emp.Address));

            //foreach (var e in result4)
            //{
            //    //h.EmpDetails();

            //    Console.WriteLine($"Name : {e.Name}, Address: {e.Address}");
            //}
            #endregion

            //int[] arr = new int[] { 3, 2, 6, 9, 1, 5, 4, 10, 8, 7 };

            //var result = (from  num in arr
            //              where num > 5 orderby num descending
            //              select num);

            ////var reult2 = (from num in result
            ////              where
            ////              select num)

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            Console.ReadLine();
        }
    }

    // POCO
    public class Holder
    {
        public string HName { get; set; }
        public string HAddress { get; set; }
        public void EmpDetails()
        {
            Console.WriteLine($"Name: {HName}, Address: {HAddress}");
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

    public class Demo
    {
        public bool Check(int x)
        {
            return x > 10;
        }

        public void Show()
        {
            Console.WriteLine("Show Method output");
        }

        public void Greet(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }

        public int Square(int x)
        {
            return x * x;
        }
    }

    public static class MyClass
    {
        public static List<Emp> MySelect(this IEnumerable<Emp> arr)
        {
            List<Emp> lst = new List<Emp>();

            foreach (var item in arr)
            {
                lst.Add(item);
            }

            return lst;
        }

        public static IEnumerable<Emp> MyWhere(this IEnumerable<Emp> arr, Func<Emp, bool> predicate)
        {
            List<Emp> filretedEmpData = new List<Emp>();
            foreach (var emp in arr)
            {
                if (predicate(emp))
                {
                    filretedEmpData.Add(emp);
                }
            }

            return filretedEmpData;
        }
    }
}
