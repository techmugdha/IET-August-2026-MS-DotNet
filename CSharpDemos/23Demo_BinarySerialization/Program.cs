using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace _23Demo_BinarySerialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp emp = new Emp();
            emp.Id = 13;
            emp.Name = "Hugh Jackman";
            emp.Address = "NYC";

            string filePath = @"D:\2026\DotNet\IET Aug 2026\CSharpDemos\23Demo_BinarySerialization\Data\empdata.txt";

            FileStream fs = null;

            #region Serialize
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            //}

            //BinaryFormatter bf = new BinaryFormatter();
            //bf.Serialize(fs, emp);

            //fs.Close();
            //Console.WriteLine("Done");
            #endregion

            #region DeSerialize
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            //}
            //else
            //{
            //    Console.WriteLine("File does not exisits!");
            //}

            //BinaryFormatter bf = new BinaryFormatter();
            //Emp e = bf.Deserialize(fs) as Emp;

            //fs.Close();
            //Console.WriteLine($"{e.Id}, {e.Name}, {e.Address}");
            #endregion
        }
    }

    [Serializable] // Attributes
    public class Emp
    {
        private int _Id;

        [NonSerialized]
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
