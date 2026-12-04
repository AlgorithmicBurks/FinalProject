using System.Configuration;
using System.Data.SqlTypes;
using System.Runtime.InteropServices.Marshalling;

namespace FinalProject
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadDesserts();
        }

        private void LoadCusotmers()
        {
            // Query the Customers table
        }

        private void LoadDesserts()
        {
            // Query the Desserts table
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            int customerId = Convert.ToInt32(cboCustomers.SelectedValue);
            int dessertId = Convert.ToInt32(cboDesserts.SelectedValue);

            // Insert the order into the Orders table

            string sql = "INSERT INTO Orders (CustomerId, DessertId) VALUES (@CustomerId, @DessertId)";
        }

        using (SqlConnection conn = new SqlConnection(ConnectionString)) 
        {
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@CustomerId", customerId);
            cmd.Parameters.AddWithValue("@DessertId", dessertId);
            cmd.Parameters.AddWithValue("@Score", score);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        MessageBox.Show("Review added successfully!");

    }
}
