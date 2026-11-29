namespace AICMS_GUI
{
    partial class AdminDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblDashboard;
        private Label lblWelcome;
        private Label lblCases;
        private Label lblSearchBy;

        private ComboBox cmbSearchBy;
        private TextBox txtSearchValue;
        private DataGridView dvgCases;

        private Button btnSearch;
        private Button btnRefresh;
        private Button btnLogout;
        private Button btnViewDetails;
        private Button btnDeleteCase;
        private Button btnViewUsers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblDashboard = new Label();
            lblWelcome = new Label();
            lblCases = new Label();
            lblSearchBy = new Label();
            cmbSearchBy = new ComboBox();
            txtSearchValue = new TextBox();
            dvgCases = new DataGridView();
            btnSearch = new Button();
            btnRefresh = new Button();
            btnLogout = new Button();
            btnViewDetails = new Button();
            btnDeleteCase = new Button();
            btnViewUsers = new Button();
            ((System.ComponentModel.ISupportInitialize)dvgCases).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.Location = new Point(30, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(114, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "AICMS";
            // 
            // lblDashboard
            // 
            lblDashboard.AutoSize = true;
            lblDashboard.Font = new Font("Segoe UI", 14F);
            lblDashboard.Location = new Point(32, 70);
            lblDashboard.Name = "lblDashboard";
            lblDashboard.Size = new Size(224, 25);
            lblDashboard.TabIndex = 1;
            lblDashboard.Text = "Administrator Dashboard";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 11F);
            lblWelcome.Location = new Point(32, 115);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(173, 20);
            lblWelcome.TabIndex = 2;
            lblWelcome.Text = "Welcome, Administrator!";
            // 
            // lblCases
            // 
            lblCases.AutoSize = true;
            lblCases.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCases.Location = new Point(32, 165);
            lblCases.Name = "lblCases";
            lblCases.Size = new Size(226, 21);
            lblCases.TabIndex = 3;
            lblCases.Text = "All Academic Integrity Cases";
            // 
            // lblSearchBy
            // 
            lblSearchBy.AutoSize = true;
            lblSearchBy.Location = new Point(32, 218);
            lblSearchBy.Name = "lblSearchBy";
            lblSearchBy.Size = new Size(71, 19);
            lblSearchBy.TabIndex = 4;
            lblSearchBy.Text = "Search by:";
            // 
            // cmbSearchBy
            // 
            cmbSearchBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchBy.Location = new Point(115, 213);
            cmbSearchBy.Name = "cmbSearchBy";
            cmbSearchBy.Size = new Size(170, 25);
            cmbSearchBy.TabIndex = 5;
            // 
            // txtSearchValue
            // 
            txtSearchValue.Location = new Point(300, 213);
            txtSearchValue.Name = "txtSearchValue";
            txtSearchValue.Size = new Size(270, 25);
            txtSearchValue.TabIndex = 6;
            // 
            // dvgCases
            // 
            dvgCases.AllowUserToAddRows = false;
            dvgCases.AllowUserToDeleteRows = false;
            dvgCases.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dvgCases.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgCases.BackgroundColor = Color.White;
            dvgCases.Location = new Point(32, 265);
            dvgCases.MultiSelect = false;
            dvgCases.Name = "dvgCases";
            dvgCases.ReadOnly = true;
            dvgCases.RowHeadersVisible = false;
            dvgCases.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgCases.Size = new Size(928, 290);
            dvgCases.TabIndex = 7;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(585, 210);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 32);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "Search";
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(850, 160);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 35);
            btnRefresh.TabIndex = 9;
            btnRefresh.Text = "Refresh";
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Location = new Point(850, 30);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(110, 35);
            btnLogout.TabIndex = 10;
            btnLogout.Text = "Logout";
            // 
            // btnViewDetails
            // 
            btnViewDetails.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnViewDetails.Location = new Point(680, 580);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(130, 40);
            btnViewDetails.TabIndex = 11;
            btnViewDetails.Text = "View Details";
            // 
            // btnDeleteCase
            // 
            btnDeleteCase.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDeleteCase.Location = new Point(830, 580);
            btnDeleteCase.Name = "btnDeleteCase";
            btnDeleteCase.Size = new Size(130, 40);
            btnDeleteCase.TabIndex = 12;
            btnDeleteCase.Text = "Delete Case";
            // 
            // btnViewUsers
            // 
            btnViewUsers.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnViewUsers.Location = new Point(32, 580);
            btnViewUsers.Name = "btnViewUsers";
            btnViewUsers.Size = new Size(130, 40);
            btnViewUsers.TabIndex = 13;
            btnViewUsers.Text = "View Users";
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 650);
            Controls.Add(lblTitle);
            Controls.Add(lblDashboard);
            Controls.Add(lblWelcome);
            Controls.Add(lblCases);
            Controls.Add(lblSearchBy);
            Controls.Add(cmbSearchBy);
            Controls.Add(txtSearchValue);
            Controls.Add(dvgCases);
            Controls.Add(btnSearch);
            Controls.Add(btnRefresh);
            Controls.Add(btnLogout);
            Controls.Add(btnViewDetails);
            Controls.Add(btnDeleteCase);
            Controls.Add(btnViewUsers);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1000, 650);
            Name = "AdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AICMS - Admin Dashboard";
            Load += AdminDashboard_Load;
            ((System.ComponentModel.ISupportInitialize)dvgCases).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}