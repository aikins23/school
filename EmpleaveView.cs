using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI.WinForms;
using Guna.UI2.WinForms;
using kingdom_Preparatory_School_Management_System.Common;
using kingdom_Preparatory_School_Management_System.Data;
using kingdom_Preparatory_School_Management_System.Services;

namespace kingdom_Preparatory_School_Management_System
{
    public class EmpleaveView : Form
    {
        private readonly LeaveService _leaveService;
        private Label statusLabel;
        private DataTable leaveTable;

        private static readonly System.Drawing.Color Navy = UiTheme.Navy;

        // Designer fields
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox1;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox4;
        private Guna.UI.WinForms.GunaButton gunaButton2;
        private Guna.UI.WinForms.GunaDataGridView data;
        private System.Windows.Forms.DataGridViewImageColumn VIEW;
        private Guna2TextBox txtID;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI.WinForms.GunaButton gunaButton3;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox3;
        public Guna.UI.WinForms.GunaComboBox cmb_cd;
        private System.Windows.Forms.MenuStrip menuStrip1;

        public EmpleaveView()
        {
            InitializeComponent();
            var repo = new LeaveRepository(AppConfig.ConnectionString);
            _leaveService = new LeaveService(repo);
            BuildModernLayout();
            NavigationSidebar.AddTo(this);
            UiTheme.Apply(this);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Name = "EmpleaveView";
            this.Text = "Employee Leave History";
            this.Load += new System.EventHandler(this.EmpleaveView_Load);
            this.ResumeLayout(false);
        }

        private void BuildModernLayout()
        {
            SuspendLayout();
            BackColor = UiTheme.Page;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(230, 20, 20, 20) };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var pnlHeader = new Panel { Dock = DockStyle.Fill };
            pnlHeader.Controls.Add(new Label { Text = "Leave View", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Navy, AutoSize = true });
            root.Controls.Add(pnlHeader, 0, 0);

            var pnlFilters = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            txtID = new Guna2TextBox { Width = 150, PlaceholderText = "Search ID..." };
            txtID.TextChanged += (s, e) => ApplyFilters();
            
            pnlFilters.Controls.Add(txtID);
            root.Controls.Add(pnlFilters, 0, 1);

            data = new Guna.UI.WinForms.GunaDataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
            root.Controls.Add(data, 0, 2);

            statusLabel = new Label { Dock = DockStyle.Bottom, Height = 30 };
            this.Controls.Add(statusLabel);

            Controls.Add(root);
            ResumeLayout(true);
        }

        private async System.Threading.Tasks.Task LoadData()
        {
            try {
                statusLabel.Text = "Loading...";
                leaveTable = await _leaveService.GetLeaveRequestsTableAsync();
                data.DataSource = leaveTable;
                ApplyFilters();
            } catch (Exception ex) { UIHelper.ShowError(ex.Message, "Leave View"); }
        }

        private void ApplyFilters()
        {
            if (leaveTable == null) return;
            string filter = "";
            if (!string.IsNullOrEmpty(txtID.Text)) filter = $"EmployeeID LIKE '%{txtID.Text}%'";
            leaveTable.DefaultView.RowFilter = filter;
        }

        private async void EmpleaveView_Load(object sender, EventArgs e) { await LoadData(); }
        private void gunaPictureBox1_Click(object sender, EventArgs e) { Close(); }
        private void gunaButton2_Click(object sender, EventArgs e) { _ = LoadData(); }
        private void studentsToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void employersToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void classToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void studentsToolStripMenuItem1_Click(object sender, EventArgs e) { }
        private void employersToolStripMenuItem1_Click(object sender, EventArgs e) { }
        private void classToolStripMenuItem1_Click(object sender, EventArgs e) { }
        private void makePaymentToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void cmb_cd_SelectedIndexChanged_1(object sender, EventArgs e) { _ = LoadData(); }
        private void txtID_TextChanged(object sender, EventArgs e) { ApplyFilters(); }
        private void data_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
