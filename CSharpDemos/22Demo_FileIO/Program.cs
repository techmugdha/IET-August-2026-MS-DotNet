namespace _22Demo_FileIO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"D:\2026\DotNet\IET Aug 2026\CSharpDemos\22Demo_FileIO\Data\data1.txt";

            FileStream fs = null;

            Emp emp = new Emp();
            emp.Id = 1;
            emp.Name = "Hugh Jackman";
            emp.Address = "NYC";

            #region StreamWriter
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            //}

            //StreamWriter writer = new StreamWriter(fs);
            ////writer.WriteLine("Good Morning!");
            ////writer.WriteLine("This is File IO Demonstration....");
            ////writer.WriteLine("Hugh Jackman");

            ////writer.Write(emp);

            //writer.Flush();
            //writer.Close();
            //fs.Close();

            //Console.WriteLine("Done");
            #endregion

            #region StreamReader
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            //}
            //else
            //{
            //    Console.WriteLine("File does not exsist!");
            //}

            //StreamReader reader = new StreamReader(fs);
            //string data = reader.ReadToEnd();

            //reader.Close();
            //fs.Close();

            //Console.WriteLine(data); 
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

    }
}
