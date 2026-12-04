namespace FinalProject
{
    partial class Dessert_Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblDessertName = new Label();
            lblDescription = new Label();
            lblPrice = new Label();
            txtDessertName = new TextBox();
            txtDescription = new TextBox();
            txtPrice = new TextBox();
            btnSaveDessert = new Button();
            SuspendLayout();
            // 
            // lblDessertName
            // 
            lblDessertName.AutoSize = true;
            lblDessertName.Location = new Point(145, 88);
            lblDessertName.Name = "lblDessertName";
            lblDessertName.Size = new Size(105, 20);
            lblDessertName.TabIndex = 0;
            lblDessertName.Text = "Dessert Name:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(162, 156);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(88, 20);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Description:";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(197, 229);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(44, 20);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "Price:";
            // 
            // txtDessertName
            // 
            txtDessertName.Location = new Point(278, 81);
            txtDessertName.Name = "txtDessertName";
            txtDessertName.Size = new Size(125, 27);
            txtDessertName.TabIndex = 3;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(278, 149);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(125, 27);
            txtDescription.TabIndex = 4;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(278, 222);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(125, 27);
            txtPrice.TabIndex = 5;
            // 
            // btnSaveDessert
            // 
            btnSaveDessert.Location = new Point(197, 298);
            btnSaveDessert.Name = "btnSaveDessert";
            btnSaveDessert.Size = new Size(157, 80);
            btnSaveDessert.TabIndex = 6;
            btnSaveDessert.Text = "Save Dessert";
            btnSaveDessert.UseVisualStyleBackColor = true;
            btnSaveDessert.Click += btnSaveDessert_Click;
            // 
            // Dessert_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSaveDessert);
            Controls.Add(txtPrice);
            Controls.Add(txtDescription);
            Controls.Add(txtDessertName);
            Controls.Add(lblPrice);
            Controls.Add(lblDescription);
            Controls.Add(lblDessertName);
            Name = "Dessert_Form";
            Text = "Dessert_Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDessertName;
        private Label lblDescription;
        private Label lblPrice;
        private TextBox txtDessertName;
        private TextBox txtDescription;
        private TextBox txtPrice;
        private Button btnSaveDessert;
    }
}