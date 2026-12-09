using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject
{
    public class CustomerDB
    {
        private string connectionString = "Data Source=DESKTOP-0J2K3F9;Initial Catalog=CustomerReviews;Integrated Security=True";

        public void AddCustomer(string name, string email, DateTime dateOfBirth)
        {
            string sql = @"INSERT INTO Customers(Name, Email, DateOfBirth) VALUES(@Name, @Email, @DateOfBirth)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

            public List<Customer> GetCustomers()
        {
            List<Customer> customers = new List<Customer>();
            string sql = "SELECT CustomerId, Name, Email, DateOfBirth FROM Customers";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Customer customer = new Customer
                        {
                            CustomerId = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Email = reader.GetString(2),
                            DateOfBirth = reader.GetDateTime(3)
                        };
                        customers.Add(customer);
                    }
                }
            }
            return customers;
        }
    }
}
