namespace _09Demo_Property
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region old approach
            //Emp emp = new Emp();
            //emp.set_Id(22);
            //int id = emp.get_Id();

            //emp.set_Name("Hugh JAckman");

            //Console.WriteLine($"Id : {id}, Name: {emp.get_Name()}"); 
            #endregion

            Emp emp = new Emp();
            emp.Id = 12; // setter

            Console.WriteLine("Enter name: ");
            emp.Name = Console.ReadLine(); // setter

            Console.WriteLine($"Id: {emp.Id}, Name: {emp.Name}"); // getter

            if (emp.isActive)
            {
                for (int i = 0; i < emp.Numbers.Length; i++)
                {
                    Console.WriteLine($"{emp.Numbers[i].ToString()}");
                }
            }
        }
    }
    public class Emp
    {
        // Fields
        #region Old getter and setter approach
        //private int _Id;
        //private string _Name;

        //// we have to write getter and setter methods mannually
        //public void set_Id(int id)
        //{
        //    _Id = id;
        //}

        //public int get_Id()
        //{
        //    return _Id;
        //}

        //public void set_Name(string nm)
        //{
        //    _Name = nm;
        //}

        //public string get_Name()
        //{
        //    return _Name;
        //} 
        #endregion

        private int _Id;
        private string _Name;

        private bool _isActive = true;

        private int[] _Numbers = new int[] { 1, 2, 3, 4, 5 };
        // Property

        public int[] Numbers
        {
            get { return _Numbers; }
        }
        public bool isActive
        {
            get { return _isActive; }
        }
        public string Name
        {
            set
            {
                if (value == "Hugh Jackman")
                {
                    _Name = value;
                }
                else
                {
                    Console.WriteLine("Not acceptable");
                }
            }
            get
            {
                return _Name;
            }
        }

        public int Id
        {
            set
            {
                _Id = value;
            }
            get
            {
                return _Id;
            }
        }
    }
}
