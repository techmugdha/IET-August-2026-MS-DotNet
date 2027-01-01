using Microsoft.Data.SqlClient;
using System.Data;

namespace _40Demo_Disconnected
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conStr = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=IETDb;Integrated Security=True";

            #region Select
            //SqlConnection con = new SqlConnection(conStr);

            //SqlDataAdapter da = new SqlDataAdapter("Select * from Emp",con);

            //// To fetch primary key schema from database 
            //da.MissingSchemaAction = MissingSchemaAction.AddWithKey;

            //DataTable dt = new DataTable(); // POCO

            //// con - open / fire the select query / reader the records till -1 / initialize dt collection of rows and columns/ close the connection
            //da.Fill(dt);

            ////DataRow
            //    //DataColumn
            //foreach (DataRow row in dt.Rows)
            //{
            //    Console.WriteLine($"Id: {row["Id"]}, Name: {row["Name"]}, Address: {row["Address"]}");
            //}
            #endregion

           
            DataTable dt = new DataTable();

            DataColumn col1 = new DataColumn("Id", typeof(int));
            DataColumn col2 = new DataColumn("Name", typeof(string));
            DataColumn col3 = new DataColumn("Address", typeof(string));

            dt.Columns.Add(col1);
            dt.Columns.Add(col2);
            dt.Columns.Add(col3);

            dt.PrimaryKey = new DataColumn[] { col1};

            SqlConnection con = new SqlConnection(conStr);
            SqlCommand cmd = new SqlCommand("Select * from Emp", con);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DataRow row = dt.NewRow(); // [col1, col2, col3]
                row["Id"] =Convert.ToInt32(reader["Id"]);
                row["Name"] = reader["Name"].ToString();
                row["Address"] = reader["Address"].ToString();

                dt.Rows.Add(row);
            }
            con.Close();


            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine($"Id: {row["Id"]}, Name: {row["Name"]}, Address: {row["Address"]}");
            }


            DataSet ds = new DataSet();
            ds.Tables.Add(dt);
            //ds.WriteXml(fs)
            //ds.Tables["Dept"]
            Console.ReadKey();
        }
    }
}
