using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject
{
    /// <summary>
    /// Handles all database operations related to customers, including retrieving customer data and adding new customers to the database.
    /// </summary>
    public class CustomerDB
    {
        private string connectionString = "Data Source=DESKTOP-0J2K3F9;Initial Catalog=CustomerReviews;Integrated Security=True";

        public List<Customer> GetCustomers()
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection conn = SqlConnection(connectionString))
            {
                string sql = "SELECT CustomerId, Name, Email, DateOf Birth FROM Customers";

                SqlCommand cmd = new SqlCommand(sql, conn);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Customer customer = new Customer();
                    customer.CustomerId = Convert.ToInt32(reader["CustomerId"]);
                    customer.Name = reader["Name"].ToString();
                    customer.Email = reader["Email"].ToString();
                    customer.DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                    customers.Add(customer);
                }
            }
        }

        /// <summary>
        /// This adds a new customer to the Customers table in the database with the provided name, email, and date of birth.
        /// </summary>
        /// <param name="name">The customers name</param>
        /// <param name="email">The customers email</param>
        /// <param name="dateOfBirth">The customers date of birth</param>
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

        /// <summary>
        /// This retrieves all customers from the database and returns them as a list of Customer objects.
        /// </summary>
        /// <returns></returns>
        public List<Customer> GetCustomers()
        {
            // Store customer records retrieved from the database in a list of Customer objects
            List<Customer> customers = new List<Customer>();

            // Query all customer information from the Customers table in the database
            string sql = "SELECT CustomerId, Name, Email, DateOfBirth FROM Customers";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);

                // Open the database connection
                conn.Open();
                
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // Read each customer record from the database and create a Customer object for each record
                    while (reader.Read())
                    {
                        Customer customer = new Customer
                        {
                            CustomerId = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Email = reader.GetString(2),
                            DateOfBirth = reader.GetDateTime(3)
                        };

                        // Add customer to the list of customers
                        customers.Add(customer);
                    }
                }
            }

            // Return the completed customer list to the caller
            return customers;
        }
    }
}
