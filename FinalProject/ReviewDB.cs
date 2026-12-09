using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace FinalProject
{
    /// <summary>
    /// This handles all the database operations related to reviews, including adding new reviews to the database.
    /// </summary>
    public class ReviewDB
    {
        private string connectionString = "Data Source=DESKTOP-0J2K3F9;Initial Catalog=CustomerReviews;Integrated Security=True";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="dessertId"></param>
        /// <param name="score"></param>
        public void AddReview(int customerId, int dessertId, int score)
        {
            string sql = @"INSERT INTO Reviews(CustomerId, DessertId, Score) VALUES(@CustomerId, @DessertId, @Score)";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@DessertId", dessertId);
                cmd.Parameters.AddWithValue("@Score", score);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
