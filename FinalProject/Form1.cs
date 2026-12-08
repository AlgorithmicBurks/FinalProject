using System.Configuration;
using System.Data.SqlTypes;
using System.Runtime.InteropServices.Marshalling;
using System.Data;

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

        private void LoadCustomers()
        {
            Database db = new Database();

            cboCustomers.DataSource = db.GetCustomers();
            cboCustomers.DisplayMember = "Name";
            cboCustomers.ValueMember = "CustomerId";
        }

        private void LoadDesserts()
        {
            Database db = new Database();
            
            cboDesserts.DataSource = db.GetDesserts();
            cboDesserts.DisplayMember = "Name";
            cboDesserts.ValueMember = "DessertId";
        }

        /// <summary>
        /// Opens the customer form as a modal dialog.
        /// </summary>
        /// <param name="sender">The control that raised the event.</param>
        /// <param name="e">The event data associated with the click.</param>
        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
           Database db = new Database();

           db.AddReview(
               Convert.ToInt32(cboCustomers.SelectedValue), 
               Convert.ToInt32(cboDesserts.SelectedValue), 
               Convert.ToInt32(txtBxReviewScore.Text));
            MessageBox.Show("Review added successfully!");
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
            Database db = new Database();

            int customerId = Convert.ToInt32(cboCustomers.SelectedValue);
            int dessertId = Convert.ToInt32(cboDesserts.SelectedValue);
            int score = Convert.ToInt32(txtBxReviewScore.Text);

            db.AddReview(customerId, dessertId, score);

            MessageBox.Show("Review added successfully!");
        }
    }
}
