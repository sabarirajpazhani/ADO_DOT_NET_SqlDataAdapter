using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace SQLDataAdapter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string DBLink = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            string SelectQuery = "select * from Employees";

            using(SqlConnection conn = new SqlConnection( DBLink ))
            {
                conn.Open();
                using(SqlCommand cmd = conn.CreateCommand())
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(SelectQuery, conn);  
                    
                    DataTable dt = new DataTable();

                    SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                    adapter.Fill(dt);

                    dt.Rows[0]["Emp_Name"] = "Sabari Raj";
                    dt.Rows[0]["Emp_Email"] = "SabariRaj@gmail.com";

                    adapter.Update(dt);

                    foreach (DataRow r in dt.Rows)
                    {
                        Console.WriteLine(r["Emp_Name"] + "  -  " + r["Emp_Email"]);
                    }
                }

                DataTable dtable = new DataTable("Customers");

                DataColumn custID = new DataColumn("ID");
                custID.DataType = typeof(int);
                custID.Unique = true;
                custID.AutoIncrement = true;
                custID.AutoIncrementSeed = 100;
                custID.AutoIncrementStep = 1;
                custID.AllowDBNull = false;
                dtable.Columns.Add(custID);

                DataColumn custName = new DataColumn("Cust_Name");   
                custName.DataType = typeof(string);
                custName.MaxLength = 50;
                custName.Unique = false;
                dtable.Columns.Add(custName);

                DataRow row1 = dtable.NewRow();
                row1["Cust_Name"] = "Sabari";
                dtable.Rows.Add(row1);

                DataRow row2 = dtable.NewRow();
                row2["Cust_Name"] = "Subha";
                dtable.Rows.Add(row2);

                foreach(DataRow r in dtable.Rows)
                {
                    Console.WriteLine(r["ID"] + "  -  " + r["Cust_Name"]);
                }


            }

        }
    }
}
