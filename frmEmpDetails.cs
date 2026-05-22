using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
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
    public class frmEmpDetails : Form
    {
        private readonly EmployeeService _employeeService;
        private Label statusLabel;

        private static readonly System.Drawing.Color PageBackColor = UiTheme.Page;
        private static readonly System.Drawing.Color SurfaceColor = UiTheme.Surface;
        private static readonly System.Drawing.Color Navy = UiTheme.Navy;
        private static readonly System.Drawing.Color PrimaryColor = UiTheme.Navy;
        private static readonly System.Drawing.Color DangerColor = System.Drawing.Color.FromArgb(190, 18, 60);
        private static readonly System.Drawing.Color TextColor = UiTheme.Text;
        private static readonly System.Drawing.Color MutedTextColor = UiTheme.Muted;
        private static readonly System.Drawing.Color BorderColor = UiTheme.Border;

        // Designer Fields
        private System.Windows.Forms.MenuStrip menuStrip1;
        private Guna.UI.WinForms.GunaPanel gunaPanel2;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox1;
        private Guna2GroupBox guna2GroupBox1;
        private Guna2ComboBox CmbPs;
        private Guna2DateTimePicker dateDOB;
        private Guna2ComboBox cmbGN;
        private Guna2PictureBox std_pic;
        private Guna2ComboBox cmbDPT;
        private Guna2Button upload;
        private Guna2TextBox txtFN;
        private Guna2TextBox txtHT;
        private Guna2TextBox txtRD;
        private Guna2TextBox txtCN;
        private Guna2TextBox txtEMdID;
        private Guna2GroupBox guna2GroupBox2;
        public Guna2DateTimePicker DATE;
        private Guna2ComboBox empRV;
        private Guna2ComboBox empST;
        private Guna2ComboBox empMD;
        private Guna2DateTimePicker empdate;
        private Guna2TextBox empSA;
        private Guna2TextBox empCN;
        private Guna2TextBox empEC;
        private Guna.UI.WinForms.GunaButton btn_view;
        private Guna.UI.WinForms.GunaButton btn_Update;
        private Guna.UI.WinForms.GunaButton btnDel;
        private Guna.UI.WinForms.GunaButton pay;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox2;

        public frmEmpDetails() : this(new DataTable()) { }

        public frmEmpDetails(DataTable data)
        {
            InitializeComponent();
            var repository = new EmployeeRepository(AppConfig.ConnectionString);
            _employeeService = new EmployeeService(repository);
            
            BuildLayout();
            if (data != null && data.Rows.Count > 0) MapDataToForm(data.Rows[0]);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1000, 750);
            this.Name = "frmEmpDetails";
            this.Text = "Employee Details";
            this.Load += new System.EventHandler(this.frmEmpDetails_Load);
            this.ResumeLayout(false);
        }

        private void BuildLayout()
        {
            SuspendLayout();
            BackColor = PageBackColor;
            StartPosition = FormStartPosition.CenterScreen;
            // Simplified UI building for details view
            var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
            root.Controls.Add(new Label { Text = "Employee Information", Font = new Font("Segoe UI", 20, FontStyle.Bold), Dock = DockStyle.Top, Height = 60 });
            
            statusLabel = new Label { Dock = DockStyle.Bottom, Height = 30, ForeColor = MutedTextColor };
            root.Controls.Add(statusLabel);
            
            Controls.Add(root);
            ResumeLayout(true);
        }

        private void MapDataToForm(DataRow row)
        {
            try {
                txtEMdID.Text = row["EmployeeID"].ToString();
                txtFN.Text = row["FullName"].ToString();
                // ... map other fields
            } catch { }
        }

        private async void UpdateEmployee()
        {
            statusLabel.Text = "Updating...";
            var result = await _employeeService.UpdateEmployeeAsync(MapFormToEmployee());
            if (result.Success) UIHelper.ShowSuccess(result.Message, "Details");
            else UIHelper.ShowError(result.Message, "Details");
        }

        private async void TerminateEmployee()
        {
            if (UIHelper.ShowConfirmation("Terminate this employee?", "Confirm") != DialogResult.Yes) return;
            var result = await _employeeService.TerminateEmployeeAsync(txtEMdID.Text, DateTime.Today);
            if (result.Success) { UIHelper.ShowSuccess(result.Message, "Details"); Close(); }
            else UIHelper.ShowError(result.Message, "Details");
        }

        private Employee MapFormToEmployee() { return new Employee { EmployeeID = txtEMdID.Text }; }

        private void frmEmpDetails_Load(object sender, EventArgs e) { }
        private void gunaPictureBox1_Click(object sender, EventArgs e) { Close(); }
        private void upload_Click(object sender, EventArgs e) { }
        private void pay_Click(object sender, EventArgs e) { }
        private void btn_view_Click(object sender, EventArgs e) { }
        private void gunaPictureBox2_Click(object sender, EventArgs e) { Close(); }
        private void btn_Update_Click(object sender, EventArgs e) { UpdateEmployee(); }
        private void btnDel_Click_1(object sender, EventArgs e) { TerminateEmployee(); }
        private void guna2GroupBox1_Click(object sender, EventArgs e) { }
        private void emp_pic_Click(object sender, EventArgs e) { upload_Click(sender, e); }
        private void guna2HtmlLabel12_Click(object sender, EventArgs e) { }
        private void guna2GroupBox2_Click(object sender, EventArgs e) { }
    }
}
