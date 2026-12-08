using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Runtime.InteropServices.Marshalling;

namespace FinalProject
{
    public class Database
    {
        private string connectionString = @"Data Source=DESKTOP-IO003BM\\MSSQLSERVER01;Initial Catalog=BonSucre;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

        public void AddDessert(string name, string description, decimal price)
        {
            string sql = @"INSERT INTO Desserts (Name, Description, Price) VALUES(@Name, @Description, @Price)";

            using (SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-IO003BM\\MSSQLSERVER01;Initial Catalog=BonSucre;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Description", description);
                cmd.Parameters.AddWithValue("@Price", price);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void AddCustomer(string name, string email, DateTime DateOfBirth)
        {
            string sql = @"INSERT INTO Customers(Name, Email, DateOfBirth) VALUES(@Name, @Email, @DateOfBirth)";

            using (SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-IO003BM\\MSSQLSERVER01;Initial Catalog=BonSucre;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void AddReview(int customerId, int dessertId, int score)
        {
            string sql = @"INSERT INTO Reviews (CustomerId, DessertId, Score) VALUES (@CustomerId, @DessertId, @Score)";
            using (SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-IO003BM\\MSSQLSERVER01;Initial Catalog=BonSucre;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@DessertId", dessertId);
                cmd.Parameters.AddWithValue("@Score", score);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetCustomers()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-IO003BM\\MSSQLSERVER01;Initial Catalog=BonSucre;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
))
            {
                string sql = "SELECT CustomerId, Name FROM Customers";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.Fill(dt);
            }

            return dt;
        }

        public DataTable GetDesserts()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-IO003BM\\MSSQLSERVER01;Initial Catalog=BonSucre;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
))
            {
                string sql = "SELECT DessertId, Name FROM Desserts";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.Fill(dt);
            }

            return dt;
        }
    }
}
