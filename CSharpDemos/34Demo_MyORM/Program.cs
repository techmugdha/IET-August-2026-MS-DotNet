using _33Demo_TableAttribute;
using System.Reflection;

namespace _34Demo_MyORM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\2026\DotNet\IET Aug 2026\CSharpDemos\32Demo_EmployeeLib\bin\Debug\net10.0\32Demo_EmployeeLib.dll";

            Assembly asmRef = Assembly.LoadFrom(path);
            Type[] allTypes = asmRef.GetTypes();
            for (int i = 0; i < allTypes.Length; i++)
            {
                Type type = allTypes[i];// Emp

                string query = "CREATE TABLE ";

                Attribute[] allTypeAttr = type.GetCustomAttributes().ToArray();

                for (int j = 0; j < allTypeAttr.Length; j++)
                {
                    Attribute currentAttr = allTypeAttr[j];
                    if (currentAttr is TableAttribute)
                    {
                        TableAttribute t = currentAttr as TableAttribute;

                        //"CREATE TABLE Emp("
                        query = query + t.TableName + "(";
                    }
                }

                PropertyInfo[] allProperties = type.GetProperties();

                for (int j = 0; j < allProperties.Length; j++)
                {
                    PropertyInfo prop = allProperties[j];

                    Attribute[] propAttr = prop.GetCustomAttributes().ToArray();
                    for (int k = 0; k < propAttr.Length; k++)
                    {
                        Attribute pAttr = propAttr[k];
                        if (pAttr is ColumnAttribute)
                        {
                            ColumnAttribute c = pAttr as ColumnAttribute;

                            //"CREATE TABLE Emp(Id int, Name varchar(50), Address varchar(50),"
                            query = query + c.ColumnName + " " + c.ColumnType + ",";
                        }
                    }
                }

                //"CREATE TABLE Emp(Id int, Name varchar(50), Address varchar(50),"

                query = query.TrimEnd(',') + ")";

                //"CREATE TABLE Emp(Id int, Name varchar(50), Address varchar(50))"
                Console.WriteLine(query);

                string filePath = @"D:\2026\DotNet\IET Aug 2026\CSharpDemos\34Demo_MyORM\SQLQueries\sqlquery.sql";

                File.WriteAllText(filePath, query);
                Console.WriteLine("done");
            }
        }
    }
}
