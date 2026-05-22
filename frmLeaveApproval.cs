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
using kingdom_Preparatory_School_Management_System.Models;

namespace kingdom_Preparatory_School_Management_System
{
    public class frmLeaveApproval : Form
    {
        private readonly LeaveService _leaveService;
        private Guna.UI.WinForms.GunaDataGridView leaveGrid;
        private Guna.UI.WinForms.GunaComboBox statusFilter;
        private Guna2TextBox txtSearchId;
        private Label resultLabel;
        private DataTable leaveTable;

        private static readonly System.Drawing.Color Navy = UiTheme.Navy;
        private static readonly System.Drawing.Color Surface = UiTheme.Surface;

        // Designer Fields
        private System.Windows.Forms.MenuStrip menuStrip1;
        private Guna.UI.WinForms.GunaPanel gunaPanel2;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox1;
        private Guna.UI.WinForms.GunaButton gunaButton2;
        private Guna.UI.WinForms.GunaComboBox cmb_cd;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox2;
        private Guna2TextBox txtID;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox3;
        private Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI.WinForms.GunaButton gunaButton1;

        public frmLeaveApproval()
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
            this.ClientSize = new System.Drawing.Size(1164, 720);
            this.Name = "frmLeaveApproval";
            this.Text = "Leave Management & Approval";
            this.Load += new System.EventHandler(this.frmLeaveApproval_Load);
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
            pnlHeader.Controls.Add(new Label { Text = "Leave Management", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Navy, AutoSize = true });
            root.Controls.Add(pnlHeader, 0, 0);

            var pnlFilters = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            statusFilter = new Guna.UI.WinForms.GunaComboBox { Width = 150 };
            statusFilter.Items.AddRange(new object[] { "ALL", "PENDING", "APPROVED", "REJECTED" });
            statusFilter.SelectedIndex = 0;
            statusFilter.SelectedIndexChanged += (s, e) => ApplyFilters();

            txtSearchId = new Guna2TextBox { Width = 150, PlaceholderText = "Search ID..." };
            txtSearchId.TextChanged += (s, e) => ApplyFilters();

            resultLabel = new Label { AutoSize = true, Margin = new Padding(10, 10, 0, 0) };
            
            pnlFilters.Controls.Add(new Label { Text = "Status:", AutoSize = true, Margin = new Padding(0, 10, 5, 0) });
            pnlFilters.Controls.Add(statusFilter);
            pnlFilters.Controls.Add(txtSearchId);
            pnlFilters.Controls.Add(resultLabel);
            root.Controls.Add(pnlFilters, 0, 1);

            leaveGrid = new Guna.UI.WinForms.GunaDataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
            leaveGrid.CellDoubleClick += (s, e) => OpenDetails();
            root.Controls.Add(leaveGrid, 0, 2);

            Controls.Add(root);
            ResumeLayout(true);
        }

        private async System.Threading.Tasks.Task LoadLeaveRequests()
        {
            try
            {
                resultLabel.Text = "Loading...";
                leaveTable = await _leaveService.GetLeaveRequestsTableAsync();
                leaveGrid.DataSource = leaveTable;
                ApplyFilters();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message, "Leave Approval"); }
        }

        private void ApplyFilters()
        {
            if (leaveTable == null) return;
            string filter = "";
            if (statusFilter.SelectedIndex > 0) filter = $"Status = '{statusFilter.Text}'";
            if (!string.IsNullOrEmpty(txtSearchId.Text))
            {
                if (filter != "") filter += " AND ";
                filter += $"EmployeeID LIKE '%{txtSearchId.Text}%'";
            }
            leaveTable.DefaultView.RowFilter = filter;
            resultLabel.Text = $"Found: {leaveTable.DefaultView.Count}";
        }

        private void OpenDetails()
        {
            if (leaveGrid.CurrentRow == null) return;
            var req = new LeaveRequest {
                LeaveID = Convert.ToInt32(leaveGrid.CurrentRow.Cells["LeaveID"].Value),
                EmployeeID = leaveGrid.CurrentRow.Cells["EmployeeID"].Value.ToString(),
                EmployeeName = leaveGrid.CurrentRow.Cells["EmployeeName"].Value.ToString(),
                Status = leaveGrid.CurrentRow.Cells["Status"].Value.ToString()
            };
            var frm = new frmLeaveDetails(req);
            if (frm.ShowDialog() == DialogResult.OK) _ = LoadLeaveRequests();
        }

        private async void frmLeaveApproval_Load(object sender, EventArgs e) { await LoadLeaveRequests(); }
        private void gunaPictureBox1_Click(object sender, EventArgs e) { Close(); }
    }
}
