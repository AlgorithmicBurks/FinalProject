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

        /// <summary>
        /// This inserts a new dessert record into the Desserts table in the database.
        /// </summary>
        /// <param name="name">The name of the dessert.</param>
        /// <param name="description">The description of the dessert.</param>
        /// <param name="price">The price of the dessert.</param>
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

        /// <summary>
        /// This inserts a new customer into the customers table in the database.
        /// </summary>
        /// <param name="name">The name of the customer.</param>
        /// <param name="email">The email of the customer.</param>
        /// <param name="DateOfBirth">The date of birth of the customer.</param>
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

        /// <summary>
        /// This inserts a review into the Reviews table in the database.
        /// </summary>
        /// <param name="customerId">The ID of the customer who wrote the review.</param>
        /// <param name="dessertId">The ID of the dessert being reviewed.</param>
        /// <param name="score">The score given by the customer.</param>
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

        /// <summary>
        /// This retrieves all customers for the customer combo box in the review form. It returns a DataTable containing the CustomerId and Name of each customer in the database.
        /// </summary>
        /// <returns></returns>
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

        /// <summary>
        /// This retrieves all the desserts for the dessert combobox in the review form. It returns a DataTable containing the DessertId and Name of each dessert in the database.
        /// </summary>
        /// <returns></returns>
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
