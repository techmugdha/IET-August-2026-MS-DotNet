namespace _08Demo_Logger
{
    internal class Program
    {
        static void Main(string[] args)
        {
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
        private Logger _logger = null;
        public MySqlServer()
        {
            //_logger = new Logger();
            _logger = Logger.GetLogger();
        }
        public void Insert()
        {
            //code here...
            Console.WriteLine("Insert done in MySql Db.");
            _logger.Log("Insert ops done with MySql Server");

        }
        public void Update()
        {
            //code here...
            Console.WriteLine("Update done in MySql Db.");
            _logger.Log("Update ops done with MySql Server");
        }
        public void Delete()
        {
            //code here...
            Console.WriteLine("Delete done in MySql Db.");
            _logger.Log("Delete ops done with MySql Server");
        }
    }
    public class OracleServer : IDatabase // Logic
    {
        private Logger _logger = null;
        public OracleServer()
        {
            //_logger = new Logger();
            _logger = Logger.GetLogger();
        }
        public void Insert()
        {
            //code here...
            Console.WriteLine("Insert done in Oracle Db.");
            _logger.Log("Insert ops done with Oracle Server");

        }
        public void Update()
        {
            //code here...
            Console.WriteLine("Update done in Oracle Db.");
            _logger.Log("Update ops done with Oracle Server");
        }
        public void Delete()
        {
            //code here...
            Console.WriteLine("Delete done in Oracle Db.");
            _logger.Log("Delete ops done with Oracle Server");
        }
    }

    public class MSSqlServer : IDatabase // Logic
    {
        private Logger _logger = null;
        public MSSqlServer()
        {
            //_logger = new Logger();
            _logger = Logger.GetLogger();
        }
        public void Insert()
        {
            //code here...
            Console.WriteLine("Insert done in MS Sql Db.");
            _logger.Log("Insert ops done with MS Sql Server");
        }
        public void Update()
        {
            //code here...
            Console.WriteLine("Update done in  MS Sql Db.");
            _logger.Log("Update ops done with MS Sql Server");
        }
        public void Delete()
        {
            //code here...
            Console.WriteLine("Delete done in  MS Sql Db.");
            _logger.Log("Delete ops done with MS Sql Server");
        }
    }

    // Singleton Design Pattern 
    public class Logger
    {
        private static Logger _logger = new Logger();
        private Logger()
        {
            Console.WriteLine("Logger object gets created ...");
        }
        public static Logger GetLogger()
        { 
            return _logger;
        }
        public void Log(string message)
        {
            // there is code of File IO ops :  txt file
            // code  - open file if not create file: d:// path log.txt
            Console.WriteLine($"Logged - {message} at {DateTime.Now.ToString()}");
        }
    }
}
