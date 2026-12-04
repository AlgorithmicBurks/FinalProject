using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class Dessert_Form : Form
    {
        public Dessert_Form()
        {
            InitializeComponent();
        }

        private void btnSaveDessert_Click(object sender, EventArgs e)
        {
            string sql = @"INSERT INTO Desserts (Name, Description, Price) VALUES (@Name, @Description, @Price)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Dessert added successfully!");
        }
    }
}
