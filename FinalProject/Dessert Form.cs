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
            try
            { 
                Database db = new Database();

                db.AddDessert(txtDessertName.Text, txtDescription.Text, decimal.Parse(txtPrice.Text));

                MessageBox.Show("Dessert added successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred while adding dessert: " + ex.Message);
            }
        }
    }
}
