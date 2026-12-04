using System.Configuration;
using System.Data.SqlTypes;
using System.Runtime.InteropServices.Marshalling;
using System.Data.SqlClient;

namespace FinalProject
{
    public partial class MainForm : Form
    {   
        private string connectionString = @"Server=localhost;Database=BonSucreDB;Trusted_Connection=True;TrusteServerCerificate=True;";
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadDesserts();
        }

        private void LoadCustomers()
        {
            // Query the Customers table
        }

        private void LoadDesserts()
        {
            // Query the Desserts table
        }

        /// <summary>
        /// Opens the customer form as a modal dialog.
        /// </summary>
        /// <param name="sender">The control that raised the event.</param>
        /// <param name="e">The event data associated with the click.</param>
        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            Customer_Form form = new Customer_Form();
            form.ShowDialog();
        }

        /// <summary>
        /// Opens the dessert form as a modal dialog.
        /// </summary>
        /// <param name="sender">The control that raised the event.</param>
        /// <param name="e">The event data associated with the click.</param>
        private void btnAddDessert_Click(object sender, EventArgs e)
        {
            Dessert_Form form = new Dessert_Form();
            form.ShowDialog();
        }

        /// <summary>
        /// Adds the selected customer and dessert review to the database.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void btnAddReview_Click_1(object sender, EventArgs e)
        {
            int customerId = Convert.ToInt32(cboCustomers.SelectedValue);
            int dessertId = Convert.ToInt32(cboDesserts.SelectedValue);
            int score = Convert.ToInt32(txtScore.Text);

            string sql = @"INSERT INTO Reviews (CustomerId, DessertId, Score) VALUES (@CustomerId, @DessertId, @Score)";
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
}
