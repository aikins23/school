using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI.WinForms;
using Guna.UI2.WinForms;
using kingdom_Preparatory_School_Management_System.Common;
using kingdom_Preparatory_School_Management_System.Data;
using kingdom_Preparatory_School_Management_System.Services;

namespace kingdom_Preparatory_School_Management_System
{
    public class frmEmpView : Form
    {
        private readonly EmployeeService _employeeService;
        private Label resultLabel;
        private DataTable employeeTable;

        private static readonly System.Drawing.Color PageBackColor = System.Drawing.Color.FromArgb(246, 248, 251);
        private static readonly System.Drawing.Color SurfaceColor = System.Drawing.Color.White;
        private static readonly System.Drawing.Color SidebarBackColor = System.Drawing.Color.FromArgb(17, 35, 58);
        private static readonly System.Drawing.Color PrimaryColor = System.Drawing.Color.FromArgb(31, 99, 198);
        private static readonly System.Drawing.Color TextColor = System.Drawing.Color.FromArgb(25, 36, 49);
        private static readonly System.Drawing.Color MutedTextColor = System.Drawing.Color.FromArgb(93, 108, 123);
        private static readonly System.Drawing.Color BorderColor = System.Drawing.Color.FromArgb(219, 226, 236);

        // Designer Fields
        private System.Windows.Forms.MenuStrip menuStrip1;
        private Guna.UI.WinForms.GunaDataGridView data;
        private Guna.UI.WinForms.GunaPanel gunaPanel1;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox6;
        private Guna.UI.WinForms.GunaComboBox cmb_cd;
        private Guna2TextBox txtID;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox2;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox1;
        private Guna.UI.WinForms.GunaButton gunaButton1;
        private Guna.UI.WinForms.GunaButton gunaButton2;
        private System.Windows.Forms.DataGridViewImageColumn VIEW;
        private Guna2HtmlLabel guna2HtmlLabel1;

        public frmEmpView()
        {
            InitializeComponent();
            var repository = new EmployeeRepository(AppConfig.ConnectionString);
            _employeeService = new EmployeeService(repository);
            
            BuildLayout();
            NavigationSidebar.AddTo(this);
            UiTheme.Apply(this);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Name = "frmEmpView";
            this.Text = "Staff Directory";
            this.Load += new System.EventHandler(this.frmEmpView_Load);
            this.ResumeLayout(false);
        }

        private void BuildLayout()
        {
            SuspendLayout();
            BackColor = PageBackColor;
            StartPosition = FormStartPosition.CenterScreen;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(230, 20, 20, 20) };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var pnlHeader = new Panel { Dock = DockStyle.Fill };
            pnlHeader.Controls.Add(new Label { Text = "Staff Directory", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = SidebarBackColor, AutoSize = true });
            
            var btnAdd = new Guna2Button { Text = "New Employee", FillColor = PrimaryColor, Width = 150, Height = 36, Location = new Point(780, 15), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnAdd.Click += (s, e) => new frmEmployee().Show();
            pnlHeader.Controls.Add(btnAdd);
            root.Controls.Add(pnlHeader, 0, 0);

            var pnlFilters = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            txtID = new Guna2TextBox { Width = 200, PlaceholderText = "Search Name or ID..." };
            txtID.TextChanged += (s, e) => ApplyFilters();
            
            cmb_cd = new Guna.UI.WinForms.GunaComboBox { Width = 150 };
            cmb_cd.Items.Add("All Departments");
            cmb_cd.SelectedIndex = 0;
            cmb_cd.SelectedIndexChanged += (s, e) => ApplyFilters();
            
            resultLabel = new Label { AutoSize = true, Margin = new Padding(10, 10, 0, 0) };
            
            pnlFilters.Controls.Add(txtID);
            pnlFilters.Controls.Add(new Label { Text = " Dept:", AutoSize = true, Margin = new Padding(10, 10, 5, 0) });
            pnlFilters.Controls.Add(cmb_cd);
            pnlFilters.Controls.Add(resultLabel);
            root.Controls.Add(pnlFilters, 0, 1);

            data = new Guna.UI.WinForms.GunaDataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
            data.CellDoubleClick += (s, e) => OpenDetails();
            root.Controls.Add(data, 0, 2);

            Controls.Add(root);
            ResumeLayout(true);
        }

        private async Task LoadEmployees()
        {
            try {
                resultLabel.Text = "Loading...";
                employeeTable = await _employeeService.GetEmployeesTableAsync();
                data.DataSource = employeeTable;
                
                var depts = await _employeeService.GetDepartmentsAsync();
                foreach (var d in depts) if (!cmb_cd.Items.Contains(d)) cmb_cd.Items.Add(d);
                
                ApplyFilters();
            } catch (Exception ex) { UIHelper.ShowError(ex.Message, "Directory"); }
        }

        private void ApplyFilters()
        {
            if (employeeTable == null) return;
            string filter = "";
            if (cmb_cd.SelectedIndex > 0) filter = $"Department = '{cmb_cd.Text}'";
            if (!string.IsNullOrEmpty(txtID.Text))
            {
                if (filter != "") filter += " AND ";
                filter += $"[FullName] LIKE '%{txtID.Text}%' OR [EmployeeID] LIKE '%{txtID.Text}%'";
            }
            employeeTable.DefaultView.RowFilter = filter;
            resultLabel.Text = $"Found: {employeeTable.DefaultView.Count}";
        }

        private void OpenDetails()
        {
            if (data.CurrentRow == null) return;
            DataTable dt = employeeTable.Clone();
            dt.ImportRow(((DataRowView)data.CurrentRow.DataBoundItem).Row);
            new frmEmpDetails(dt).Show();
        }

        private async void frmEmpView_Load(object sender, EventArgs e) { await LoadEmployees(); }
        private void aPPLICATIONToolStripMenuItem_Click(object sender, EventArgs e) { new frmEmployee().Show(); }
        private void gunaPictureBox6_Click(object sender, EventArgs e) { Close(); }
        private void cmb_cd_SelectedIndexChanged(object sender, EventArgs e) { ApplyFilters(); }
        private void txtID_TextChanged(object sender, EventArgs e) { ApplyFilters(); }
        private void gunaPictureBox2_Click(object sender, EventArgs e) { }
        private void gunaButton1_Click(object sender, EventArgs e) { new frmEmployee().Show(); }
        private async void gunaButton2_Click_1(object sender, EventArgs e) { await LoadEmployees(); }
        private void data_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
