using _38Demo_Connected.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace _38Demo_Connected.DAL
{
    // Data Context Layer which communicates with SqlExpress Server on behalf of .Net Application
    public class IETDbContext
    {
        // Config file read - get connection string
        // context should gets intialized with all connection string info

        // I am combibing DbCOntext and EMpsCOntext here itself:

        string conStr = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=IETDb;Integrated Security=True";

        // Buissness Logic : Contract 

        public List<Emp> SelectRecords()
        {
            List<Emp> allEmps = new List<Emp>();

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string selectQuery = "SELECT * FROM Emp";

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = selectQuery;
                    cmd.CommandType = System.Data.CommandType.Text;

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        allEmps.Add(new Emp()
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Address = reader["Address"].ToString()
                        });
                    }
                }
            }

            return allEmps;
        }

        public Emp SelectById(int id)
        {
            List<Emp> allEmps = SelectRecords();

            var result = (from emp in allEmps
                          where emp.Id == id
                          select emp).FirstOrDefault();
            //if(result != null)
            return result;
        }

        public int InsertRecords(Emp empToBeInserted) 
        {
            int noOfRowsAfftected = 0;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string insertQuery = $"Insert into Emp values({empToBeInserted.Id},'{empToBeInserted.Name}','{empToBeInserted.Address}')";

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = insertQuery;
                    cmd.CommandType = System.Data.CommandType.Text;

                    con.Open();
                    noOfRowsAfftected = cmd.ExecuteNonQuery();
                }
            }

            return noOfRowsAfftected;
        }
        public int UpdateRecords(Emp empToBeUpdated, int id) 
        {
            int noOfRowsAfftected = 0;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string updateQuery = $"Update Emp set Name='{empToBeUpdated.Name}', Address='{empToBeUpdated.Address}' where Id = {id}";

                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = updateQuery;
                    cmd.CommandType = System.Data.CommandType.Text;

                    con.Open();
                    noOfRowsAfftected = cmd.ExecuteNonQuery();
                }
            }

            return noOfRowsAfftected;
        }
        public int DeleteRecords(int id)
        {
            int noOfRowsAfftected = 0;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string deleteQuery = $"Delete from Emp where Id = {id}";
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = deleteQuery;
                    cmd.CommandType = System.Data.CommandType.Text;

                    con.Open();
                    noOfRowsAfftected = cmd.ExecuteNonQuery();
                }
            }

            return noOfRowsAfftected;
        }

        public void InsertDepartment(string deptName)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = "InsertDepartment";
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@DepartmentName", deptName);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void InsertEmployee(string empName, int deptId)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = "InsertEmployee";
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@EmployeeName", empName);
                    cmd.Parameters.AddWithValue("@DepartmentId", deptId);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void GetEmployeeByDeptId(int id)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandText = "GetEmployeeByDepartment";
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DepartmentId", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"Id: {Convert.ToInt32(reader["EmployeeId"])}, Name: {reader["EmployeeName"].ToString()}");
                        }
                    }
                }
            }
        }

    }
}
