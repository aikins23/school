using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using kingdom_Preparatory_School_Management_System.Common;
using kingdom_Preparatory_School_Management_System.Data;
using kingdom_Preparatory_School_Management_System.Services;

namespace kingdom_Preparatory_School_Management_System
{
    public class frmDashboardCharts : Form
    {
        private readonly DashboardService _dashboardService;

        // Colors matching the school dashboard palette
        private static readonly System.Drawing.Color PageBackColor  = System.Drawing.Color.FromArgb(245, 247, 250);
        private static readonly System.Drawing.Color SurfaceColor   = System.Drawing.Color.White;
        private static readonly System.Drawing.Color NavyColor      = System.Drawing.Color.FromArgb(17, 35, 58);
        private static readonly System.Drawing.Color PrimaryColor   = System.Drawing.Color.FromArgb(17, 35, 58);
        private static readonly System.Drawing.Color GreenColor     = System.Drawing.Color.FromArgb(22, 163, 74);
        private static readonly System.Drawing.Color RedColor       = System.Drawing.Color.FromArgb(190, 18, 60);
        private static readonly System.Drawing.Color AmberColor     = System.Drawing.Color.FromArgb(255, 191, 0);
        private static readonly System.Drawing.Color PurpleColor    = System.Drawing.Color.FromArgb(83, 76, 167);
        private static readonly System.Drawing.Color TextColor      = System.Drawing.Color.FromArgb(30, 41, 59);
        private static readonly System.Drawing.Color MutedColor     = System.Drawing.Color.FromArgb(93, 108, 123);
        private static readonly System.Drawing.Color BorderColor    = System.Drawing.Color.FromArgb(219, 226, 236);

        private Label statusLabel;

        // Chart controls
        private Chart chartFees;
        private Chart chartEnrollment;
        private Chart chartExams;
        private Chart chartTrend;
        private bool chartsLoaded;

        public frmDashboardCharts()
        {
            InitializeComponent();
            var repository = new DashboardRepository(AppConfig.ConnectionString);
            _dashboardService = new DashboardService(repository);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Name = "frmDashboardCharts";
            this.Text = "School Analytics Dashboard";
            this.Load += new System.EventHandler(this.frmDashboardCharts_Load);
            this.ResumeLayout(false);
        }

        private async void frmDashboardCharts_Load(object sender, EventArgs e)
        {
            BuildLayout();
            await LoadAnalyticsData();
        }

        private void BuildLayout()
        {
            SuspendLayout();
            BackColor = PageBackColor;
            // Layout building logic...
            ResumeLayout(true);
        }

        private async Task LoadAnalyticsData()
        {
            try {
                // Loading logic...
            } catch { }
        }

        private void gunaPictureBox1_Click(object sender, EventArgs e) { Close(); }
    }
}
