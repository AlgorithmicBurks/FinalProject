namespace FinalProject
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAddReview = new Button();
            grpBxAddReview = new GroupBox();
            txtBxReviewScore = new TextBox();
            cboDesserts = new ComboBox();
            cboCustomers = new ComboBox();
            lblReviewScore = new Label();
            lblDessert = new Label();
            lblCustomer = new Label();
            btnAddCustomer = new Button();
            btnAddDessert = new Button();
            grpBxAddReview.SuspendLayout();
            SuspendLayout();
            // 
            // btnAddReview
            // 
            btnAddReview.Location = new Point(77, 263);
            btnAddReview.Name = "btnAddReview";
            btnAddReview.Size = new Size(149, 60);
            btnAddReview.TabIndex = 0;
            btnAddReview.Text = "Add Review";
            btnAddReview.UseVisualStyleBackColor = true;
            btnAddReview.Click += btnAddReview_Click_1;
            // 
            // grpBxAddReview
            // 
            grpBxAddReview.Controls.Add(txtBxReviewScore);
            grpBxAddReview.Controls.Add(cboDesserts);
            grpBxAddReview.Controls.Add(cboCustomers);
            grpBxAddReview.Controls.Add(lblReviewScore);
            grpBxAddReview.Controls.Add(lblDessert);
            grpBxAddReview.Controls.Add(lblCustomer);
            grpBxAddReview.Controls.Add(btnAddReview);
            grpBxAddReview.Location = new Point(45, 40);
            grpBxAddReview.Name = "grpBxAddReview";
            grpBxAddReview.Size = new Size(352, 352);
            grpBxAddReview.TabIndex = 1;
            grpBxAddReview.TabStop = false;
            grpBxAddReview.Text = "Add Review";
            // 
            // txtBxReviewScore
            // 
            txtBxReviewScore.Location = new Point(172, 183);
            txtBxReviewScore.Name = "txtBxReviewScore";
            txtBxReviewScore.Size = new Size(125, 27);
            txtBxReviewScore.TabIndex = 6;
            // 
            // cboDesserts
            // 
            cboDesserts.FormattingEnabled = true;
            cboDesserts.Location = new Point(172, 113);
            cboDesserts.Name = "cboDesserts";
            cboDesserts.Size = new Size(151, 28);
            cboDesserts.TabIndex = 5;
            // 
            // cboCustomers
            // 
            cboCustomers.FormattingEnabled = true;
            cboCustomers.Location = new Point(172, 45);
            cboCustomers.Name = "cboCustomers";
            cboCustomers.Size = new Size(151, 28);
            cboCustomers.TabIndex = 4;
            // 
            // lblReviewScore
            // 
            lblReviewScore.AutoSize = true;
            lblReviewScore.Location = new Point(43, 190);
            lblReviewScore.Name = "lblReviewScore";
            lblReviewScore.Size = new Size(97, 20);
            lblReviewScore.TabIndex = 3;
            lblReviewScore.Text = "Review Score";
            // 
            // lblDessert
            // 
            lblDessert.AutoSize = true;
            lblDessert.Location = new Point(82, 121);
            lblDessert.Name = "lblDessert";
            lblDessert.Size = new Size(58, 20);
            lblDessert.TabIndex = 2;
            lblDessert.Text = "Dessert";
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(68, 53);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(72, 20);
            lblCustomer.TabIndex = 1;
            lblCustomer.Text = "Customer";
            // 
            // btnAddCustomer
            // 
            btnAddCustomer.Location = new Point(498, 85);
            btnAddCustomer.Name = "btnAddCustomer";
            btnAddCustomer.Size = new Size(228, 112);
            btnAddCustomer.TabIndex = 2;
            btnAddCustomer.Text = "Add Customer";
            btnAddCustomer.UseVisualStyleBackColor = true;
            btnAddCustomer.Click += btnAddCustomer_Click;
            // 
            // btnAddDessert
            // 
            btnAddDessert.Location = new Point(498, 230);
            btnAddDessert.Name = "btnAddDessert";
            btnAddDessert.Size = new Size(228, 115);
            btnAddDessert.TabIndex = 3;
            btnAddDessert.Text = "Add Dessert";
            btnAddDessert.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAddDessert);
            Controls.Add(btnAddCustomer);
            Controls.Add(grpBxAddReview);
            Name = "MainForm";
            Text = "Bon Sucre";
            Load += MainForm_Load;
            grpBxAddReview.ResumeLayout(false);
            grpBxAddReview.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnAddReview;
        private GroupBox grpBxAddReview;
        private Label lblReviewScore;
        private Label lblDessert;
        private Label lblCustomer;
        private TextBox txtBxReviewScore;
        private ComboBox cboDesserts;
        private ComboBox cboCustomers;
        private Button btnAddCustomer;
        private Button btnAddDessert;
    }
}
