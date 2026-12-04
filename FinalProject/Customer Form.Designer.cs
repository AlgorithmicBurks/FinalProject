namespace FinalProject
{
    partial class Customer_Form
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
            lblName = new Label();
            lblEmail = new Label();
            dtpDOB = new DateTimePicker();
            lblDateOfBirth = new Label();
            txtName = new TextBox();
            txtEmail = new TextBox();
            btnSaveCustomer = new Button();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(194, 121);
            lblName.Name = "lblName";
            lblName.Size = new Size(52, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Name:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(197, 190);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Email:";
            // 
            // dtpDOB
            // 
            dtpDOB.Location = new Point(289, 265);
            dtpDOB.Name = "dtpDOB";
            dtpDOB.Size = new Size(250, 27);
            dtpDOB.TabIndex = 2;
            // 
            // lblDateOfBirth
            // 
            lblDateOfBirth.AutoSize = true;
            lblDateOfBirth.Location = new Point(149, 265);
            lblDateOfBirth.Name = "lblDateOfBirth";
            lblDateOfBirth.Size = new Size(97, 20);
            lblDateOfBirth.TabIndex = 3;
            lblDateOfBirth.Text = "Date of Birth:";
            // 
            // txtName
            // 
            txtName.Location = new Point(304, 118);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(304, 190);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(125, 27);
            txtEmail.TabIndex = 5;
            // 
            // btnSaveCustomer
            // 
            btnSaveCustomer.Location = new Point(242, 328);
            btnSaveCustomer.Name = "btnSaveCustomer";
            btnSaveCustomer.Size = new Size(187, 80);
            btnSaveCustomer.TabIndex = 6;
            btnSaveCustomer.Text = "Save Customer";
            btnSaveCustomer.UseVisualStyleBackColor = true;
            btnSaveCustomer.Click += btnSaveCustomer_Click;
            // 
            // Customer_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSaveCustomer);
            Controls.Add(txtEmail);
            Controls.Add(txtName);
            Controls.Add(lblDateOfBirth);
            Controls.Add(dtpDOB);
            Controls.Add(lblEmail);
            Controls.Add(lblName);
            Name = "Customer_Form";
            Text = "Customer_Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblEmail;
        private DateTimePicker dtpDOB;
        private Label lblDateOfBirth;
        private TextBox txtName;
        private TextBox txtEmail;
        private Button btnSaveCustomer;
    }
}