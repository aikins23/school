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
    public class EXAMSVIEW : Form
    {
        private readonly ExamService _examService;
        private Guna.UI.WinForms.GunaDataGridView resultsGrid;
        private Guna2TextBox txtSearchId;
        private Guna.UI.WinForms.GunaComboBox comboTerm;
        private Guna.UI.WinForms.GunaComboBox comboYear;
        private Label resultLabel;
        private DataTable resultsTable;

        private static readonly System.Drawing.Color Navy = UiTheme.Navy;

        // Designer fields
        private Guna.UI.WinForms.GunaButton gunaButton2;
        public Guna.UI.WinForms.GunaComboBox cmb_cd;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox2;
        private Guna2TextBox txtID;
        private Guna.UI.WinForms.GunaDataGridView data;
        private System.Windows.Forms.DataGridViewImageColumn VIEW;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI.WinForms.GunaButton gunaButton1;
        private System.Windows.Forms.MenuStrip menuStrip1;

        public EXAMSVIEW()
        {
            InitializeComponent();
            var repo = new ExamRepository(AppConfig.ConnectionString);
            _examService = new ExamService(repo);
            BuildModernLayout();
            NavigationSidebar.AddTo(this);
            UiTheme.Apply(this);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1164, 720);
            this.Name = "EXAMSVIEW";
            this.Text = "Academic Reports & Exam View";
            this.Load += new System.EventHandler(this.EXAMSVIEW_Load_1);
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
            pnlHeader.Controls.Add(new Label { Text = "Academic Performance", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Navy, AutoSize = true });
            root.Controls.Add(pnlHeader, 0, 0);

            var pnlFilters = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            txtSearchId = new Guna2TextBox { Width = 150, PlaceholderText = "Student ID..." };
            txtSearchId.TextChanged += (s, e) => ApplyFilters();

            comboTerm = new Guna.UI.WinForms.GunaComboBox { Width = 120 };
            comboTerm.Items.AddRange(new object[] { "ALL", "TERM 1", "TERM 2", "TERM 3" });
            comboTerm.SelectedIndex = 0;
            comboTerm.SelectedIndexChanged += (s, e) => ApplyFilters();

            resultLabel = new Label { AutoSize = true, Margin = new Padding(10, 10, 0, 0) };

            pnlFilters.Controls.Add(new Label { Text = "ID:", AutoSize = true, Margin = new Padding(0, 10, 5, 0) });
            pnlFilters.Controls.Add(txtSearchId);
            pnlFilters.Controls.Add(new Label { Text = "Term:", AutoSize = true, Margin = new Padding(10, 10, 5, 0) });
            pnlFilters.Controls.Add(comboTerm);
            pnlFilters.Controls.Add(resultLabel);
            root.Controls.Add(pnlFilters, 0, 1);

            resultsGrid = new Guna.UI.WinForms.GunaDataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false };
            resultsGrid.CellDoubleClick += (s, e) => ViewFullReport();
            root.Controls.Add(resultsGrid, 0, 2);

            var btnPrint = new Guna.UI.WinForms.GunaButton { Text = "Generate PDF Report", BaseColor = Navy, ForeColor = Color.White, Width = 180, Height = 40, Location = new Point(750, 15), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnPrint.Click += (s, e) => UIHelper.ShowInfo("PDF generation logic is being initialized.", "Reports");
            pnlHeader.Controls.Add(btnPrint);

            Controls.Add(root);
            ResumeLayout(true);
        }

        private async System.Threading.Tasks.Task LoadResults()
        {
            try
            {
                resultLabel.Text = "Loading results...";
                resultsTable = await _examService.GetResultsReportTableAsync();
                resultsGrid.DataSource = resultsTable;
                ApplyFilters();
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message, "Exam View"); }
        }

        private void ApplyFilters()
        {
            if (resultsTable == null) return;
            string filter = "";
            if (comboTerm.SelectedIndex > 0) filter = $"Term = '{comboTerm.Text}'";
            if (!string.IsNullOrEmpty(txtSearchId.Text))
            {
                if (filter != "") filter += " AND ";
                filter += $"StudentID LIKE '%{txtSearchId.Text}%'";
            }
            resultsTable.DefaultView.RowFilter = filter;
            resultLabel.Text = $"Found: {resultsTable.DefaultView.Count}";
        }

        private void ViewFullReport()
        {
            if (resultsGrid.CurrentRow == null) return;
            UIHelper.ShowInfo("Opening detailed academic report...", "Student Report");
        }

        private async void EXAMSVIEW_Load_1(object sender, EventArgs e) { await LoadResults(); }
        private void EXAMSVIEW_Load(object sender, EventArgs e) { }
    }
}
