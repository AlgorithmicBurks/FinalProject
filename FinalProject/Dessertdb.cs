using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace FinalProject
{
    /// <summary>
    /// Handles all the database operations related to desserts, including retrieving dessert data and adding new desserts to the database.
    /// </summary>
    public class DessertDB
    {
        private string connectionString = "Data Source=DESKTOP-0J2K3F9;Initial Catalog=CustomerReviews;Integrated Security=True";

        /// <summary>
        /// This adds a new dessert record to the desserts table in the database with the provided name, description, and price.
        /// </summary>
        /// <param name="name">The name of the dessert</param>
        /// <param name="description">The description of the dessert</param>
        /// <param name="price">The price of the dessert</param>
        public void AddDessert(string name, string description, decimal price)
        {
            // SQL statement used to insert a new dessert record into the Desserts table in the database
            string sql = @"INSERT INTO Desserts(Name, Description, Price) VALUES(@Name, @Description, @Price)";
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Create a SQL command object with the SQL statement and the database connection
                SqlCommand cmd = new SqlCommand(sql, conn);

                // Add parameter values to the command to prevent SQL injection attacks and ensure proper data handling
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Description", description);
                cmd.Parameters.AddWithValue("@Price", price);

                // Open connection and execute query to insert the new dessert record into the database
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// This retieves all desserts from the database and returns them as a list of Dessert objects.
        /// </summary>
        /// <returns>A list of Dessert objects</returns>
        public List<Dessert> GetDesserts()
        {
            // Create a list to store dessert records retrieved from the database
            List<Dessert> desserts = new List<Dessert>();
            
            // SQL query to retrieve all desserts
            string sql = "SELECT DessertId, Name, Description, Price FROM Desserts";
            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                
                // Open the database connection
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // Read each dessert record returned by the query and create a Dessert object for each record, adding it to the desserts list
                    while (reader.Read())
                    {
                        Dessert dessert = new Dessert
                        {
                            DessertId = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Description = reader.GetString(2),
                            Price = reader.GetDecimal(3)
                        };

                        // Return the completed list of desserts to the caller
                        desserts.Add(dessert);
                    }
                }
            }
            return desserts;
        }
    }
}
