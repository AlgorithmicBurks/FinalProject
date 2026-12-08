using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject
{
    public class Database
    {
        privae string connectionString = "Data Source=DESKTOP-IO003BM\\MSSQLSERVER01;Initial Catalog=BonSucre;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

        public void AddDessert(string name, string description, decimal price)
        {
            string sql = @"INSERT INTO Desserts (Name, Description, Price) VALUES(@Name, @Description, @Price)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Description", description);
                cmd.Parameters.AddWithValue("@Price", price);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
