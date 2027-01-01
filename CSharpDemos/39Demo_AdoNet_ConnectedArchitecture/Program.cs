using Microsoft.Data.SqlClient;

namespace _39Demo_AdoNet_ConnectedArchitecture
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string _ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=IETDb;Integrated Security=True";

            #region SELECT QUERY
            //SqlConnection con = new SqlConnection(_ConnectionString);

            //SqlCommand cmd = new SqlCommand();
            //cmd.Connection = con;
            //cmd.CommandText = "SELECT * FROM Emp";
            //cmd.CommandType = System.Data.CommandType.Text;

            //con.Open();

            //SqlDataReader reader = cmd.ExecuteReader();

            //while (reader.Read())
            //{
            //    //reader obj-  one row from database which consist f 3 columns values reader  = [ID, Name, Address]

            //    //int id = Convert.ToInt32(reader[0]); // Int : Id
            //    int id = Convert.ToInt32(reader["Id"]); //
            //    string nm = reader["Name"].ToString();
            //    string add = reader["Address"].ToString();

            //    Console.WriteLine($"Id: {id}, Name: {nm}, Address: {add}");
            //}
            //con.Close(); 
            #endregion

            #region INSERT QUERY

            //SqlConnection con = new SqlConnection(_ConnectionString);
            ////con.Database = "IETDb";

            //SqlCommand cmd = new SqlCommand("INSERT INTO Emp values(4,'Ramesh','Pune')", con);
            ////cmd.Connection = con;
            ////cmd.CommandText = "INSERT INTO Emp value(4,'Ramesh','Pune')";
            ////cmd.CommandType = System.Data.CommandType.Text;

            //con.Open();

            //int noRowsAfftected = cmd.ExecuteNonQuery();

            //con.Close();

            //if (noRowsAfftected > 0)
            //{
            //    Console.WriteLine("Inserted records successfully!!");
            //}

            #endregion


            #region UPDATE QUERY

            //SqlConnection con = new SqlConnection(_ConnectionString);
            ////con.Database = "IETDb";
            //int id = 4;
            //string nm = "Suresh";
            //string add = "UK";

            //SqlCommand cmd = new SqlCommand($"UPDATE Emp SET Name = '{nm}', Address='{add}' WHERE Id = {id}", con);

            //con.Open();

            //int noRowsAfftected = cmd.ExecuteNonQuery();

            //con.Close();

            //if (noRowsAfftected > 0)
            //{
            //    Console.WriteLine("Updated records successfully!!");
            //}

            #endregion


            #region DELETE QUERY
            //SqlConnection con = new SqlConnection(_ConnectionString);
            
            //int id = 4;

            //SqlCommand cmd = new SqlCommand($"DELETE FROM Emp WHERE Id = {id}", con);

            //con.Open();

            //int noRowsAfftected = cmd.ExecuteNonQuery();

            //con.Close();

            //if (noRowsAfftected > 0)
            //{
            //    Console.WriteLine("Deleted records successfully!!");
            //}
            #endregion

            Console.ReadKey();
        }
    }
}
