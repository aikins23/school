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
    public class frmStdView : Form
    {
        private readonly StudentService _studentService;
        private Label resultLabel;
        private DataTable studentTable;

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
        private Guna.UI.WinForms.GunaButton gunaButton1;
        private Guna.UI.WinForms.GunaButton gunaButton2;
        private System.Windows.Forms.DataGridViewImageColumn VIEW;
        private Guna2HtmlLabel guna2HtmlLabel1;

        public frmStdView()
        {
            InitializeComponent();
            var studentRepo = new StudentRepository(AppConfig.ConnectionString);
            var feeRepo = new FeeRepository(AppConfig.ConnectionString);
            _studentService = new StudentService(studentRepo, feeRepo);
            
            BuildLayout();
            NavigationSidebar.AddTo(this);
            UiTheme.Apply(this);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Name = "frmStdView";
            this.Text = "Student Directory";
            this.Load += new System.EventHandler(this.frmStdView_Load);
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
            pnlHeader.Controls.Add(new Label { Text = "Student Directory", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = SidebarBackColor, AutoSize = true });
            
            var btnAdd = new Guna2Button { Text = "New Admission", FillColor = PrimaryColor, Width = 150, Height = 36, Location = new Point(780, 15), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnAdd.Click += (s, e) => new frmAddStd().Show();
            pnlHeader.Controls.Add(btnAdd);
            root.Controls.Add(pnlHeader, 0, 0);

            var pnlFilters = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            txtID = new Guna2TextBox { Width = 200, PlaceholderText = "Search Name or ID..." };
            txtID.TextChanged += (s, e) => ApplyFilters();
            
            cmb_cd = new Guna.UI.WinForms.GunaComboBox { Width = 150 };
            cmb_cd.Items.Add("All Classes");
            foreach (var cls in AppConfig.ClassNames) cmb_cd.Items.Add(cls);
            cmb_cd.SelectedIndex = 0;
            cmb_cd.SelectedIndexChanged += (s, e) => ApplyFilters();
            
            resultLabel = new Label { AutoSize = true, Margin = new Padding(10, 10, 0, 0) };
            
            pnlFilters.Controls.Add(txtID);
            pnlFilters.Controls.Add(new Label { Text = " Class:", AutoSize = true, Margin = new Padding(10, 10, 5, 0) });
            pnlFilters.Controls.Add(cmb_cd);
            pnlFilters.Controls.Add(resultLabel);
            root.Controls.Add(pnlFilters, 0, 1);

            data = new Guna.UI.WinForms.GunaDataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
            data.CellDoubleClick += (s, e) => OpenDetails();
            root.Controls.Add(data, 0, 2);

            Controls.Add(root);
            ResumeLayout(true);
        }

        private async Task LoadStudents()
        {
            try {
                resultLabel.Text = "Loading...";
                studentTable = await _studentService.GetStudentsTableAsync();
                data.DataSource = studentTable;
                ApplyFilters();
            } catch (Exception ex) { UIHelper.ShowError(ex.Message, "Directory"); }
        }

        private void ApplyFilters()
        {
            if (studentTable == null) return;
            string filter = "";
            if (cmb_cd.SelectedIndex > 0) filter = $"ClassID = '{cmb_cd.Text}'";
            if (!string.IsNullOrEmpty(txtID.Text))
            {
                if (filter != "") filter += " AND ";
                filter += $"[FullName] LIKE '%{txtID.Text}%' OR [StudentID] LIKE '%{txtID.Text}%'";
            }
            studentTable.DefaultView.RowFilter = filter;
            resultLabel.Text = $"Found: {studentTable.DefaultView.Count}";
        }

        private void OpenDetails()
        {
            if (data.CurrentRow == null) return;
            DataTable dt = studentTable.Clone();
            dt.ImportRow(((DataRowView)data.CurrentRow.DataBoundItem).Row);
            new frmStdDetails(dt).Show();
        }

        private async void frmStdView_Load(object sender, EventArgs e) { await LoadStudents(); }
        private void gunaPictureBox6_Click(object sender, EventArgs e) { Close(); }
        private void cmb_cd_SelectedIndexChanged(object sender, EventArgs e) { ApplyFilters(); }
        private void txtID_TextChanged(object sender, EventArgs e) { ApplyFilters(); }
        private void gunaButton1_Click_1(object sender, EventArgs e) { new frmAddStd().Show(); }
        private void gunaButton2_Click(object sender, EventArgs e) { _ = LoadStudents(); }
        private void data_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void studentsToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void employersToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void adminstrationToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void studentsToolStripMenuItem1_Click(object sender, EventArgs e) { }
        private void employersToolStripMenuItem1_Click(object sender, EventArgs e) { }
        private void adminstratorsToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void makePaymentToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e) { }
    }
}
