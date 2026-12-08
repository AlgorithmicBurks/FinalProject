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

        /// <summary>
        /// Adds the dessert entered in the form to the database.
        /// </summary>
        /// <param name="sender">The control that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void btnSaveDessert_Click(object sender, EventArgs e)
        {
            try
            {
                //Create database object and call the AddDessert method to add the dessert to the database
                Database db = new Database();

                // Add the dessert entered by the user
                db.AddDessert(txtDessertName.Text, txtDescription.Text, decimal.Parse(txtPrice.Text));

                MessageBox.Show("Dessert added successfully!");
            }
            catch (Exception ex)
            {   
                // Display any database errors
                MessageBox.Show("Error occurred while adding dessert: " + ex.Message);
            }
        }
    }
}
