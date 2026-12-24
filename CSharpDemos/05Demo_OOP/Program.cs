namespace _05Demo_OOP
{
    internal class Program
    {
        // UI : SRP 
        // DRY - Do Not Repeat yourself
        static void Main(string[] args)
        {
            #region Old approach 
            //InsertIntoMySql();
            //UpdateIntoMySql();
            //DeleteIntoMySql();
            //Console.WriteLine("Hi");
            #endregion

            while (true)
            {

                Console.WriteLine("Enter your Database choice: 1. MySql, 2. Oracle, 3. MS Sql");
                int dbChoice = Convert.ToInt32(Console.ReadLine());

                DatabaseFactory factory = new DatabaseFactory();
                IDatabase someDbObject = factory.GetSomeDatabase(dbChoice);

                Console.WriteLine("Enter choice of dbOperations: 1. Insert, 2. Update, 3. Delete");
                int opChoice = Convert.ToInt32(Console.ReadLine());

                switch (opChoice)
                {
                    case 1:
                        someDbObject.Insert();
                        break;
                    case 2:
                        someDbObject.Update();
                        break;
                    case 3:
                        someDbObject.Delete();
                        break;
                    default:
                        Console.WriteLine("Invalid Db operation choice");
                        break;
                }



                Console.WriteLine("Do you want to continue? y/n: ");
                string ynChoice = Console.ReadLine().ToLower();// y/n
                if (ynChoice == "n")
                {
                    break;
                }
            }
        }

    }

    // Common Template in your application
    //  I can force all entities to implement this common template
    // all interface methods are by default Public
    // Public open contract 
    // because of interface type containers , we can avoide extra work/ code of type casting

    public interface IDatabase
    {
        void Insert();
        void Update();
        void Delete();
    }

    // Factory Design Pattern : Object producing factories
    public class DatabaseFactory
    {
        public IDatabase GetSomeDatabase(int op)
        {
            IDatabase obj = null;
            switch (op)
            {
                case 1:
                    obj = new MySqlServer();
                    break;
                case 2:
                    obj = new OracleServer();
                    break;
                case 3:
                    obj = new MSSqlServer();
                    break;
                default:
                    Console.WriteLine("Invalid Db choice!");
                    break;
            }
            return obj;
        }
    }

    // Single Responsibilty Principle (SRP) : Logic
    public class MySqlServer : IDatabase
    {
        public void Insert()
        {
            //code here...
            Console.WriteLine("Insert done in MySql Db.");
        }
        public void Update()
        {
            //code here...
            Console.WriteLine("Update done in MySql Db.");
        }
        public void Delete()
        {
            //code here...
            Console.WriteLine("Delete done in MySql Db.");
        }
    }
    public class OracleServer : IDatabase // Logic
    {
        public void Insert()
        {
            //code here...
            Console.WriteLine("Insert done in Oracle Db.");
        }
        public void Update()
        {
            //code here...
            Console.WriteLine("Update done in Oracle Db.");
        }
        public void Delete()
        {
            //code here...
            Console.WriteLine("Delete done in Oracle Db.");
        }
    }

    public class MSSqlServer : IDatabase // Logic
    {
        public void Insert()
        {
            //code here...
            Console.WriteLine("Insert done in MS Sql Db.");
        }
        public void Update()
        {
            //code here...
            Console.WriteLine("Update done in  MS Sql Db.");
        }
        public void Delete()
        {
            //code here...
            Console.WriteLine("Delete done in  MS Sql Db.");
        }
    }

}
