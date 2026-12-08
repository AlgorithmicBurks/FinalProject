using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class Customer_Form : Form
    {
        public Customer_Form()
        {
            InitializeComponent();
        }

        private void btnSaveCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                Database db = new Database();

                db.AddCustomer(txtName.Text, txtEmail.Text, DateTime.Parse(dtpDOB.Text));
                MessageBox.Show("Customer added successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred while adding customer: " + ex.Message);
            }
        }
    }
}
