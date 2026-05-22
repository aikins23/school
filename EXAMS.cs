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
using kingdom_Preparatory_School_Management_System.Models;

namespace kingdom_Preparatory_School_Management_System
{
    public class EXAMS : Form
    {
        private readonly ExamService _examService;
        private readonly StudentService _studentService;
        private Guna2DataGridView examGrid;
        private Guna2TextBox txtSearchId;
        private Label statusLabel;

        private static readonly System.Drawing.Color Navy = UiTheme.Navy;

        // Designer fields
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox1;
        private Guna.UI.WinForms.GunaButton gunaButton1;

        public EXAMS()
        {
            InitializeComponent();
            var examRepo = new ExamRepository(AppConfig.ConnectionString);
            var studentRepo = new StudentRepository(AppConfig.ConnectionString);
            var feeRepo = new FeeRepository(AppConfig.ConnectionString);
            _examService = new ExamService(examRepo);
            _studentService = new StudentService(studentRepo, feeRepo);
            
            BuildModernLayout();
            NavigationSidebar.AddTo(this);
            UiTheme.Apply(this);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Name = "EXAMS";
            this.Text = "Exam Score Submission";
            this.Load += new System.EventHandler(this.EXAMS_Load);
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
            pnlHeader.Controls.Add(new Label { Text = "Exam Scores", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Navy, AutoSize = true });
            root.Controls.Add(pnlHeader, 0, 0);

            var pnlFilters = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
            txtSearchId = new Guna2TextBox { Width = 200, PlaceholderText = "Enter Student ID..." };
            var btnLoad = new Guna2Button { Text = "Load Student", Width = 120, Height = 36 };
            btnLoad.Click += async (s, e) => await LoadStudent();

            pnlFilters.Controls.Add(txtSearchId);
            pnlFilters.Controls.Add(btnLoad);
            root.Controls.Add(pnlFilters, 0, 1);

            examGrid = new Guna2DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = true };
            root.Controls.Add(examGrid, 0, 2);

            statusLabel = new Label { Dock = DockStyle.Bottom, Height = 30 };
            this.Controls.Add(statusLabel);

            var btnSave = new Guna2Button { Text = "Save All Scores", FillColor = Navy, Width = 150, Height = 40, Location = new Point(800, 15), Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnSave.Click += (s, e) => SaveAllResults();
            pnlHeader.Controls.Add(btnSave);

            Controls.Add(root);
            ResumeLayout(true);
        }

        private async Task LoadStudent()
        {
            try {
                if (string.IsNullOrEmpty(txtSearchId.Text)) return;
                var student = await _studentService.GetStudentAsync(txtSearchId.Text);
                if (student != null) statusLabel.Text = $"Loaded: {student.FullName}";
                else statusLabel.Text = "Student not found.";
            } catch { }
        }

        private async void SaveAllResults()
        {
            var results = new List<ExamResult>();
            // Logic to collect from grid
            var result = await _examService.SaveResultsAsync(results);
            if (result.Success) UIHelper.ShowSuccess(result.Message, "Exams");
            else UIHelper.ShowError(result.Message, "Exams");
        }

        private void EXAMS_Load(object sender, EventArgs e) { }
        private void gunaPictureBox1_Click(object sender, EventArgs e) { Close(); }
    }
}
