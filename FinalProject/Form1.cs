using System.Configuration;
using System.Data.SqlTypes;
using System.Runtime.InteropServices.Marshalling;
using System.Data;
using Microsoft.Data.SqlClient;

namespace FinalProject
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        /// <summary>
        /// This loads customer and dessert data when the form opens.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadDesserts();
        }

        /// <summary>
        /// This will populate the customer combobox from the database
        /// </summary>
        private void LoadCustomers()
        {
            CustomersDB customerDB = new CustomerDB();
            cboCustomers.DataSource = customerDB.GetCustomers();
            cboCustomers.DisplayMember = "Name";
            cboCustomers.ValueMember = "CustomerId";
        }

        /// <summary>
        /// This will populate the dessert combobox from the database
        /// </summary>
        private void LoadDesserts()
        {
            DessertsDB dessertDB = new DessertsDB();

            cboDesserts.DataSource = dessertDB.GetDesserts();
            cboDesserts.DisplayMember = "Name";
            cboDesserts.ValueMember = "DessertId";
        }

        /// <summary>
        /// This will add a new review for the selected customer and dessert to the database when the Add Review button is clicked.
        /// </summary>
        /// <param name="sender">The control that raised the event.</param>
        /// <param name="e">The event data associated with the click.</param>
        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
           ReviewsDB reviewsDB = new ReviewsDB();

           reviewsDB.AddReview(
               Convert.ToInt32(cboCustomers.SelectedValue),
               Convert.ToInt32(cboDesserts.SelectedValue),
               Convert.ToInt32(txtBxReviewScore.Text),
               DateTime.Today);
            MessageBox.Show("Review added successfully!");
        }

        /// <summary>
        /// This will open the dessert form when the Add Dessert button is clicked.
        /// </summary>
        /// <param name="sender">The control that raised the event.</param>
        /// <param name="e">The event data associated with the click.</param>
        private void btnAddDessert_Click(object sender, EventArgs e)
        {
            Dessert_Form form = new Dessert_Form();
            form.ShowDialog();
        }

        /// <summary>
        /// This will add the selected customer and dessert review to the database.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void btnAddReview_Click_1(object sender, EventArgs e)
        {
            Database db = new Database();

            int customerId = Convert.ToInt32(cboCustomers.SelectedValue);
            int dessertId = Convert.ToInt32(cboDesserts.SelectedValue);
            int score = Convert.ToInt32(txtBxReviewScore.Text);

            db.AddReview(customerId, dessertId, score, DateTime.Today);

            MessageBox.Show("Review added successfully!");
        }
    }
}
