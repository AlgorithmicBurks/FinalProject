using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace FinalProject
{
    public class DessertDB
    {
        private string connectionString = "Data Source=DESKTOP-0J2K3F9;Initial Catalog=CustomerReviews;Integrated Security=True";

        public void AddDessert(string name, string description, decimal price)
        {
            string sql = @"INSERT INTO Desserts(Name, Description, Price) VALUES(@Name, @Description, @Price)";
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

        public List<Dessert> GetDesserts()
        {
            List<Dessert> desserts = new List<Dessert>();
            string sql = "SELECT DessertId, Name, Description, Price FROM Desserts";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Dessert dessert = new Dessert
                        {
                            DessertId = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Description = reader.GetString(2),
                            Price = reader.GetDecimal(3)
                        };
                        desserts.Add(dessert);
                    }
                }
            }
            return desserts;
        }
    }
}
