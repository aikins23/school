using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI.WinForms;
using Guna.UI2.WinForms;
using kingdom_Preparatory_School_Management_System.Common;
using kingdom_Preparatory_School_Management_System.Data;
using kingdom_Preparatory_School_Management_System.Services;

namespace kingdom_Preparatory_School_Management_System
{
    public class frmDashboard : Form
    {
        private readonly DashboardService _dashboardService;

        private Label studentCountLabel;
        private Label employeeCountLabel;
        private Label feesCollectedLabel;
        private Label feesBalanceLabel;
        private Label pendingLeaveLabel;
        private Label averageExamLabel;
        private Label topClassLabel;
        private Label statusLabel;
        private DataGridView recentPaymentsGrid;
        private DataGridView classSummaryGrid;
        private DataGridView leaveSummaryGrid;

        private static readonly System.Drawing.Color PageBackColor = System.Drawing.Color.FromArgb(245, 247, 250);
        private static readonly System.Drawing.Color SidebarBackColor = System.Drawing.Color.FromArgb(17, 35, 58);
        private static readonly System.Drawing.Color SidebarHoverColor = System.Drawing.Color.FromArgb(25, 48, 77);
        private static readonly System.Drawing.Color TextColor = System.Drawing.Color.FromArgb(30, 41, 59);
        private static readonly System.Drawing.Color MutedTextColor = System.Drawing.Color.FromArgb(93, 108, 123);
        private static readonly System.Drawing.Color BorderColor = System.Drawing.Color.FromArgb(219, 226, 236);

        // Designer Fields to satisfy existing code references
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem studentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem classToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem studentsToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem employersToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem classToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem makePaymentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sendComplaintsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private Guna.UI.WinForms.GunaPanel gunaPanel2;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI.WinForms.GunaButton gunaButton1;
        private Guna.UI.WinForms.GunaButton gunaButton2;
        private Guna.UI.WinForms.GunaButton gunaButton3;
        private Guna.UI.WinForms.GunaCirclePictureBox gunaCirclePictureBox1;
        private Guna.UI.WinForms.GunaButton gunaButton4;
        private Guna.UI.WinForms.GunaButton gunaButton5;
        private Guna.UI.WinForms.GunaButton gunaButton6;
        private Guna.UI.WinForms.GunaButton gunaButton7;
        private Guna.UI.WinForms.GunaButton gunaButton12;
        private Guna.UI.WinForms.GunaButton gunaButton13;
        private Guna.UI.WinForms.GunaButton gunaButton10;
        private Guna.UI.WinForms.GunaPanel gunaPanel1;
        private Guna.UI.WinForms.GunaLabel gunaLabel1;
        private Guna.UI.WinForms.GunaLabel tStd;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox2;
        private Guna.UI.WinForms.GunaPanel gunaPanel3;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox3;
        private Guna.UI.WinForms.GunaLabel ttec;
        private Guna.UI.WinForms.GunaLabel gunaLabel4;
        private Guna.UI.WinForms.GunaPanel gunaPanel4;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox4;
        private Guna.UI.WinForms.GunaLabel tfess;
        private Guna.UI.WinForms.GunaLabel gunaLabel6;

        public frmDashboard()
        {
            InitializeComponent();
            var repository = new DashboardRepository(AppConfig.ConnectionString);
            _dashboardService = new DashboardService(repository);
            BuildModernDashboard();
            ApplyRolePermissions();
            FormManager.SetMainDashboard(this);
            this.FormClosing += FrmDashboard_FormClosing;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Name = "frmDashboard";
            this.Text = "Kingdom Preparatory School Management System";
            this.Load += new System.EventHandler(this.frmDashboard_Load);
            this.ResumeLayout(false);
        }

        private void ApplyRolePermissions()
        {
            var role = AuthService.CurrentUser.Role;
            bool canManageAdmissions = (role == AuthService.UserRole.Administrator || role == AuthService.UserRole.Headmaster);
            bool canManageEmployees = (role == AuthService.UserRole.Administrator || role == AuthService.UserRole.Headmaster);
            bool canManageFees = (role == AuthService.UserRole.Administrator || role == AuthService.UserRole.Accountant || role == AuthService.UserRole.Headmaster);
            bool canManageExams = (role == AuthService.UserRole.Administrator || role == AuthService.UserRole.Teacher || role == AuthService.UserRole.Headmaster);
            bool isUserKnown = AuthService.CurrentUser.IsAuthenticated;

            EnableNavButton("Add Student", canManageAdmissions);
            EnableNavButton("View Students", isUserKnown);
            EnableNavButton("Add Employee", canManageEmployees);
            EnableNavButton("View Employees", isUserKnown);
            EnableNavButton("Fees Payment", canManageFees);
            EnableNavButton("Exams", canManageExams);
            EnableNavButton("Exam Reports", isUserKnown);
            EnableNavButton("Analytics", isUserKnown);
            EnableNavButton("Leave Requests", isUserKnown);

            if (statusLabel != null) statusLabel.Text = $"Signed in as {AuthService.CurrentUser.Username} ({role})";
        }

        private void EnableNavButton(string text, bool enabled)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TableLayoutPanel root)
                {
                    foreach (Control sidebar in root.Controls)
                    {
                        if (sidebar is Panel pnl)
                        {
                            foreach (Control nav in pnl.Controls)
                            {
                                if (nav is FlowLayoutPanel flow)
                                {
                                    foreach (Control btn in flow.Controls)
                                    {
                                        if (btn is Button b && b.Text == text)
                                        {
                                            b.Enabled = enabled;
                                            b.BackColor = enabled ? (b.Text == "Dashboard" ? System.Drawing.Color.FromArgb(17, 35, 58) : SidebarBackColor) : System.Drawing.Color.FromArgb(40, 55, 78);
                                            b.ForeColor = enabled ? System.Drawing.Color.White : System.Drawing.Color.Gray;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void FrmDashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                FormManager.CloseAllForms();
                Application.Exit();
            }
        }

        private void BuildModernDashboard()
        {
            SuspendLayout();
            Controls.Clear();
            BackColor = PageBackColor;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1280, 760);
            Size = new Size(1360, 820);

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = PageBackColor };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            root.Controls.Add(BuildSidebar(), 0, 0);
            root.Controls.Add(BuildContent(), 1, 0);
            Controls.Add(root);
            ResumeLayout(true);
        }

        private Control BuildSidebar()
        {
            var sidebar = new Panel { Dock = DockStyle.Fill, BackColor = SidebarBackColor, Padding = new Padding(18, 22, 18, 18) };
            sidebar.Controls.Add(new Label { Dock = DockStyle.Top, Height = 44, Text = "KPS Admin", ForeColor = System.Drawing.Color.White, Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft });
            var nav = new FlowLayoutPanel { Dock = DockStyle.Top, FlowDirection = FlowDirection.TopDown, WrapContents = false, Height = 520, Padding = new Padding(0, 16, 0, 0), BackColor = SidebarBackColor };
            nav.Controls.Add(CreateNavButton("Dashboard", null, true));
            nav.Controls.Add(CreateNavButton("Add Student", () => OpenForm(new frmAddStd(), true)));
            nav.Controls.Add(CreateNavButton("View Students", () => OpenForm(new frmStdView())));
            nav.Controls.Add(CreateNavButton("Add Employee", () => OpenForm(new frmEmployee())));
            nav.Controls.Add(CreateNavButton("View Employees", () => OpenForm(new frmEmpView())));
            nav.Controls.Add(CreateNavButton("Fees Payment", () => OpenForm(new frmFessPayment())));
            nav.Controls.Add(CreateNavButton("Exams", () => OpenForm(new EXAMS())));
            nav.Controls.Add(CreateNavButton("Exam Reports", () => OpenForm(new EXAMSVIEW())));
            nav.Controls.Add(CreateNavButton("Analytics", OpenAnalyticsDashboard));
            nav.Controls.Add(CreateNavButton("Leave Requests", () => OpenForm(new frmLeaveApproval())));

            if (AuthService.CurrentUser.Role == AuthService.UserRole.Administrator || AuthService.CurrentUser.Role == AuthService.UserRole.Headmaster)
            {
                nav.Controls.Add(CreateNavButton("Database Backup", RunBackup));
                nav.Controls.Add(CreateNavButton("System Logs", ViewLogs));
            }

            var exitButton = CreateNavButton("Exit", Application.Exit);
            exitButton.Dock = DockStyle.Bottom;
            sidebar.Controls.Add(exitButton);
            sidebar.Controls.Add(nav);
            return sidebar;
        }

        private Control BuildContent()
        {
            var content = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = PageBackColor, Padding = new Padding(28), ColumnCount = 1, RowCount = 4 };
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 166));

            var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = PageBackColor };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));

            var titleBlock = new Panel { Dock = DockStyle.Fill };
            titleBlock.Controls.Add(new Label { Dock = DockStyle.Top, Height = 38, Text = "Operations Dashboard", ForeColor = TextColor, Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft });
            titleBlock.Controls.Add(new Label { Dock = DockStyle.Bottom, Height = 26, Text = "Live school analytics and records access.", ForeColor = MutedTextColor, Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleLeft });

            statusLabel = new Label { Dock = DockStyle.Fill, ForeColor = MutedTextColor, Font = new Font("Segoe UI", 9.5F), TextAlign = ContentAlignment.MiddleRight };
            header.Controls.Add(titleBlock, 0, 0);
            header.Controls.Add(statusLabel, 1, 0);

            var metricGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, Padding = new Padding(0, 8, 0, 10) };
            for (int i = 0; i < 4; i++) metricGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            studentCountLabel = new Label(); employeeCountLabel = new Label(); feesCollectedLabel = new Label(); feesBalanceLabel = new Label();
            metricGrid.Controls.Add(CreateMetricCard("Students", studentCountLabel, "Active students"), 0, 0);
            metricGrid.Controls.Add(CreateMetricCard("Employees", employeeCountLabel, "Current staff"), 1, 0);
            metricGrid.Controls.Add(CreateMetricCard("Fees Collected", feesCollectedLabel, "Total payments"), 2, 0);
            metricGrid.Controls.Add(CreateMetricCard("Outstanding", feesBalanceLabel, "Unpaid balances"), 3, 0);

            content.Controls.Add(header, 0, 0);
            content.Controls.Add(metricGrid, 0, 1);
            content.Controls.Add(BuildAnalyticsGrid(), 0, 2);
            content.Controls.Add(BuildQuickActionsPanel(), 0, 3);
            return content;
        }

        private Control BuildAnalyticsGrid()
        {
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = PageBackColor };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));

            recentPaymentsGrid = CreateAnalyticsGrid(); 
            classSummaryGrid = CreateAnalyticsGrid(); 
            leaveSummaryGrid = CreateAnalyticsGrid();

            pendingLeaveLabel = new Label();
            averageExamLabel = new Label();
            topClassLabel = new Label();

            var p1 = CreateSectionPanel("Recent Payments"); p1.Controls.Add(recentPaymentsGrid);
            var p2 = CreateSectionPanel("Enrollment"); p2.Controls.Add(classSummaryGrid);
            var p3 = CreateSectionPanel("Staff Leave"); 
            
            var p3Body = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            p3Body.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            p3Body.Controls.Add(CreateInsightTile("Pending Leave", pendingLeaveLabel), 0, 0);
            p3Body.Controls.Add(leaveSummaryGrid, 0, 1);
            p3.Controls.Add(p3Body);

            var right = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 50)); right.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            right.Controls.Add(p2, 0, 0); right.Controls.Add(p3, 0, 1);

            grid.Controls.Add(p1, 0, 0); grid.Controls.Add(right, 1, 0);
            return grid;
        }

        private Control BuildQuickActionsPanel()
        {
            var panel = CreateSectionPanel("Quick Actions");
            var actions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, Padding = new Padding(18, 10, 18, 14) };
            for (int i = 0; i < 3; i++) actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            actions.Controls.Add(CreateActionButton("Register Student", () => OpenForm(new frmAddStd(), true)), 0, 0);
            actions.Controls.Add(CreateActionButton("Record Attendance", () => OpenForm(new frmAttendance())), 1, 0);
            actions.Controls.Add(CreateActionButton("Record Fees", () => OpenForm(new frmFessPayment())), 2, 0);
            actions.Controls.Add(CreateActionButton("Submit Exam Scores", () => OpenForm(new EXAMS())), 0, 1);
            actions.Controls.Add(CreateActionButton("Generate Report Cards", () => OpenForm(new EXAMSVIEW())), 1, 1);
            actions.Controls.Add(CreateActionButton("Analytics Dashboard", OpenAnalyticsDashboard), 2, 1);
            panel.Controls.Add(actions);
            return panel;
        }

        private Button CreateNavButton(string text, Action action, bool selected = false)
        {
            var b = new Button { Width = 204, Height = 42, Text = text, TextAlign = ContentAlignment.MiddleLeft, FlatStyle = FlatStyle.Flat, BackColor = selected ? System.Drawing.Color.FromArgb(17, 35, 58) : SidebarBackColor, ForeColor = System.Drawing.Color.White, Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold), Padding = new Padding(14, 0, 0, 0), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            if (action != null) b.Click += (s, a) => action();
            return b;
        }

        private Control CreateMetricCard(string title, Label valueLabel, string caption)
        {
            var p = CreateModernPanel(8); p.Padding = new Padding(18);
            var t = new Label { Dock = DockStyle.Top, Height = 26, Text = title, ForeColor = MutedTextColor, Font = new Font("Segoe UI", 9.5F) };
            valueLabel.Dock = DockStyle.Top; valueLabel.Height = 42; valueLabel.Text = "--"; valueLabel.ForeColor = TextColor; valueLabel.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            var c = new Label { Dock = DockStyle.Fill, Text = caption, ForeColor = MutedTextColor, Font = new Font("Segoe UI", 8.75F), TextAlign = ContentAlignment.BottomLeft };
            p.Controls.Add(c); p.Controls.Add(valueLabel); p.Controls.Add(t); return p;
        }

        private Control CreateSectionPanel(string title)
        {
            var p = CreateModernPanel(8); p.Padding = new Padding(0, 46, 0, 0);
            var l = new Label { Dock = DockStyle.Top, Height = 46, Padding = new Padding(18, 0, 0, 0), Text = title, ForeColor = TextColor, Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            p.Controls.Add(l); return p;
        }

        private Control CreateInsightTile(string title, Label valueLabel)
        {
            var p = CreateModernPanel(6);
            p.Padding = new Padding(12);
            var t = new Label { Dock = DockStyle.Top, Height = 20, Text = title, ForeColor = MutedTextColor, Font = new Font("Segoe UI", 9F) };
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.Text = "--";
            valueLabel.ForeColor = TextColor;
            valueLabel.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            p.Controls.Add(valueLabel);
            p.Controls.Add(t);
            return p;
        }

        private Guna2Panel CreateModernPanel(int radius) { return new Guna2Panel { BackColor = System.Drawing.Color.Transparent, FillColor = System.Drawing.Color.White, BorderColor = BorderColor, BorderThickness = 1, BorderRadius = radius, Dock = DockStyle.Fill }; }
        private DataGridView CreateAnalyticsGrid() { var g = new Guna2DataGridView { Dock = DockStyle.Fill, BackgroundColor = System.Drawing.Color.White, BorderStyle = BorderStyle.None, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect }; UiTheme.StyleDataGrid(g); return g; }
        private Control CreateActionButton(string text, Action action) { var b = new Guna2Button { Dock = DockStyle.Fill, Margin = new Padding(8), Text = text, FillColor = System.Drawing.Color.White, ForeColor = TextColor, Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold), Cursor = Cursors.Hand, BorderColor = BorderColor, BorderRadius = 6, BorderThickness = 1 }; b.Click += (s, a) => action(); return b; }

        private void OpenForm(Form form, bool hideDashboard = false) { if (form == null) return; try { form.StartPosition = FormStartPosition.CenterScreen; form.Show(); if (hideDashboard) Hide(); } catch (Exception ex) { UIHelper.ShowError(ex.Message, "Dashboard"); } }
        private void OpenAnalyticsDashboard() { new frmDashboardCharts().Show(); }

        private async void RunBackup() { var result = await DatabaseBackupService.CreateBackupAsync(); if (result.Success) UIHelper.ShowSuccess(result.Message, "Backup"); else UIHelper.ShowError(result.Message, "Backup"); }
        private void ViewLogs() { string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notifications_log.txt"); if (File.Exists(path)) System.Diagnostics.Process.Start("notepad.exe", path); }

        private async void RefreshDashboardMetrics()
        {
            try {
                if (_dashboardService == null) return;
                
                var m = await _dashboardService.GetMetricsAsync();
                if (m == null) return;

                if (studentCountLabel != null) studentCountLabel.Text = m.StudentCount.ToString(); 
                if (employeeCountLabel != null) employeeCountLabel.Text = m.EmployeeCount.ToString(); 
                if (pendingLeaveLabel != null) pendingLeaveLabel.Text = m.PendingLeaveCount.ToString();
                
                if (feesCollectedLabel != null) feesCollectedLabel.Text = "GHS " + m.TotalFeesCollected.ToString("N2"); 
                if (feesBalanceLabel != null) feesBalanceLabel.Text = "GHS " + m.TotalFeesBalance.ToString("N2");
                
                if (averageExamLabel != null) averageExamLabel.Text = m.AverageExamScore.ToString("0.0") + "%"; 
                if (topClassLabel != null) topClassLabel.Text = m.TopClass;
                
                if (recentPaymentsGrid != null) recentPaymentsGrid.DataSource = m.RecentPayments; 
                if (classSummaryGrid != null) classSummaryGrid.DataSource = m.ClassSummary; 
                if (leaveSummaryGrid != null) leaveSummaryGrid.DataSource = m.LeaveSummary;
                
                if (statusLabel != null) statusLabel.Text = "Connected | " + DateTime.Now.ToString("dd MMM yyyy, h:mm tt");
            } catch (Exception ex) { UIHelper.ShowError(ex.Message, "Dashboard"); }
        }

        private void frmDashboard_Load(object sender, EventArgs e) { RefreshDashboardMetrics(); }
        private void gunaButton12_Click(object sender, EventArgs e) { RefreshDashboardMetrics(); }

        // Designer Stubs
        private void studentsToolStripMenuItem_Click(object sender, EventArgs e) { OpenForm(new frmAddStd()); }
        private void employersToolStripMenuItem_Click(object sender, EventArgs e) { OpenForm(new frmEmployee()); }
        private void classToolStripMenuItem_Click(object sender, EventArgs e) { OpenForm(new frmClassAdmin()); }
        private void studentsToolStripMenuItem1_Click(object sender, EventArgs e) { OpenForm(new frmStdView()); }
        private void employersToolStripMenuItem1_Click(object sender, EventArgs e) { OpenForm(new frmEmpView()); }
        private void classToolStripMenuItem1_Click(object sender, EventArgs e) { OpenForm(new frmClassAdmin()); }
        private void makePaymentToolStripMenuItem_Click(object sender, EventArgs e) { OpenForm(new frmFessPayment()); }
        private void sendComplaintsToolStripMenuItem_Click(object sender, EventArgs e) { UIHelper.ShowInfo("Complaint system is being updated.", "Notifications"); }
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e) { OpenForm(new frmAbout()); }
        private void gunaPictureBox1_Click(object sender, EventArgs e) { RefreshDashboardMetrics(); }
        private void guna2Panel1_Paint(object sender, PaintEventArgs e) { }
        private void gunaButton13_Click(object sender, EventArgs e) { OpenForm(new frmLeaveApproval()); }
        private void gunaButton10_Click(object sender, EventArgs e) { OpenForm(new frmEmpLeave()); }
        private void gunaButton5_Click(object sender, EventArgs e) { OpenForm(new EXAMS()); }
        private void gunaButton4_Click(object sender, EventArgs e) { OpenForm(new frmFessPayment()); }
        private void gunaButton3_Click(object sender, EventArgs e) { OpenForm(new frmEmpView()); }
        private void gunaButton2_Click(object sender, EventArgs e) { OpenForm(new frmStdView()); }
        private void gunaButton1_Click(object sender, EventArgs e) { OpenForm(new frmAddStd()); }
        private void gunaButton7_Click(object sender, EventArgs e) { OpenAnalyticsDashboard(); }
        private void gunaButton6_Click(object sender, EventArgs e) { OpenForm(new EXAMSVIEW()); }
        private void tStd_Click(object sender, EventArgs e) { OpenForm(new frmStdView()); }
        private void gunaPanel3_Paint(object sender, PaintEventArgs e) { }
        private void gunaLabel5_Click(object sender, EventArgs e) { OpenForm(new frmAbout()); }
    }
}
