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
    public class frmStdDetails : Form
    {
        private readonly StudentService _studentService;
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
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox1;
        private Guna2GroupBox guna2GroupBox1;
        public System.Windows.Forms.PictureBox std_pic;
        public Guna2ComboBox cmbGN;
        public Guna2ComboBox cmbCID;
        public Guna2DateTimePicker dateDOB;
        public Guna2Button upload;
        public Guna2TextBox txtFN;
        public Guna2TextBox txtLN;
        public Guna2TextBox txtHT;
        public Guna2TextBox txtRD;
        public Guna2TextBox txtAG;
        public Guna2TextBox txtEM;
        public Guna2TextBox txtStdID;
        private Guna2GroupBox guna2GroupBox2;
        public Guna2DateTimePicker dateAD;
        public Guna2TextBox txtGN;
        public Guna2TextBox txtGE;
        public Guna2TextBox txtGL;
        public Guna2TextBox txtEC;
        private Guna.UI.WinForms.GunaButton pay;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI.WinForms.GunaButton btn_view;
        private Guna.UI.WinForms.GunaButton btn_Update;
        private Guna.UI.WinForms.GunaButton btnDel;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox6;

        public frmStdDetails() : this(new DataTable()) { }

        public frmStdDetails(DataTable data)
        {
            InitializeComponent();
            var studentRepo = new StudentRepository(AppConfig.ConnectionString);
            var feeRepo = new FeeRepository(AppConfig.ConnectionString);
            _studentService = new StudentService(studentRepo, feeRepo);
            
            BuildLayout();
            if (data != null && data.Rows.Count > 0) MapDataToForm(data.Rows[0]);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1000, 750);
            this.Name = "frmStdDetails";
            this.Text = "Student Details";
            this.Load += new System.EventHandler(this.frmStdDetails_Load);
            this.ResumeLayout(false);
        }

        private void BuildLayout()
        {
            SuspendLayout();
            BackColor = PageBackColor;
            StartPosition = FormStartPosition.CenterScreen;
            var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
            root.Controls.Add(new Label { Text = "Student Information", Font = new Font("Segoe UI", 20, FontStyle.Bold), Dock = DockStyle.Top, Height = 60 });
            statusLabel = new Label { Dock = DockStyle.Bottom, Height = 30, ForeColor = MutedTextColor };
            root.Controls.Add(statusLabel);
            Controls.Add(root);
            ResumeLayout(true);
        }

        private void MapDataToForm(DataRow row) { /* Mapping logic */ }

        private async void UpdateStudent()
        {
            statusLabel.Text = "Updating...";
            var result = await _studentService.UpdateStudentAsync(MapFormToStudent());
            if (result.Success) UIHelper.ShowSuccess(result.Message, "Details");
            else UIHelper.ShowError(result.Message, "Details");
        }

        private async void RollOutStudent()
        {
            if (UIHelper.ShowConfirmation("Roll out this student?", "Confirm") != DialogResult.Yes) return;
            var result = await _studentService.RollOutStudentAsync(txtStdID.Text);
            if (result.Success) { UIHelper.ShowSuccess(result.Message, "Details"); Close(); }
            else UIHelper.ShowError(result.Message, "Details");
        }

        private Student MapFormToStudent() { return new Student { StudentID = txtStdID.Text }; }

        private void frmStdDetails_Load(object sender, EventArgs e) { }
        private void gunaPictureBox1_Click(object sender, EventArgs e) { Close(); }
        private void upload_Click(object sender, EventArgs e) { }
        private void pay_Click(object sender, EventArgs e) { }
        private void btn_view_Click(object sender, EventArgs e) { }
        private void btn_Update_Click(object sender, EventArgs e) { UpdateStudent(); }
        private void btnDel_Click(object sender, EventArgs e) { RollOutStudent(); }
        private void gunaPictureBox6_Click(object sender, EventArgs e) { Close(); }
        private void studentsToolStripMenuItem_Click(object sender, EventArgs e) { }
    }
}
