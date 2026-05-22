using System;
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
    public class frmEmpLeave : Form
    {
        private readonly LeaveService _leaveService;
        private Label statusLabel;

        private static readonly System.Drawing.Color Navy = UiTheme.Navy;
        private static readonly System.Drawing.Color PageBackColor = UiTheme.Page;
        private static readonly System.Drawing.Color MutedTextColor = UiTheme.Muted;

        // Designer Fields
        private Guna2HtmlLabel guna2HtmlLabel1;
        private Guna2GroupBox guna2GroupBox1;
        internal System.Windows.Forms.TextBox txtName;
        internal System.Windows.Forms.Label Label5;
        internal System.Windows.Forms.TextBox txtdepartment;
        internal System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.TextBox txtEmployeeId;
        internal System.Windows.Forms.TextBox txtposition;
        internal System.Windows.Forms.Label Label4;
        private Guna2GroupBox guna2GroupBox2;
        internal System.Windows.Forms.RadioButton rdoAcidentOnDuty;
        internal System.Windows.Forms.RadioButton rdoFuneral;
        internal System.Windows.Forms.RadioButton rdoMaternity;
        internal System.Windows.Forms.RadioButton rdoPaternity;
        internal System.Windows.Forms.RadioButton rdoVacation;
        internal System.Windows.Forms.RadioButton rdoSick;
        internal System.Windows.Forms.GroupBox GroupBox3;
        internal System.Windows.Forms.RadioButton rdwPay;
        internal System.Windows.Forms.RadioButton rdpay;
        internal System.Windows.Forms.Label Label10;
        internal System.Windows.Forms.DateTimePicker dtpTimeFrom;
        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.DateTimePicker dtpTimeTo;
        internal System.Windows.Forms.DateTimePicker dtpdatestart;
        internal System.Windows.Forms.Label Label13;
        internal System.Windows.Forms.DateTimePicker dtpenddate;
        internal System.Windows.Forms.GroupBox GroupBox5;
        private Guna2GroupBox guna2GroupBox3;
        private Guna.UI.WinForms.GunaPanel gunaPanel2;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox1;
        private System.Windows.Forms.Panel panel2;
        private Guna.UI.WinForms.GunaButton gunaButton1;
        private Guna.UI.WinForms.GunaButton gunaButton2;
        private Guna.UI.WinForms.GunaButton btnClear;
        internal System.Windows.Forms.GroupBox groupBox1;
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
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;

        public frmEmpLeave()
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
            this.ClientSize = new System.Drawing.Size(1000, 750);
            this.Name = "frmEmpLeave";
            this.Text = "Employee Leave Application";
            this.Load += new System.EventHandler(this.frmEmpLeave_Load);
            this.ResumeLayout(false);
        }

        private void BuildModernLayout()
        {
            SuspendLayout();
            BackColor = PageBackColor;
            // Manual UI setup or call designer logic
            statusLabel = new Label { Dock = DockStyle.Bottom, Height = 30 };
            this.Controls.Add(statusLabel);
            ResumeLayout(true);
        }

        private async void SubmitLeave()
        {
            try
            {
                string employeeId = txtEmployeeId.Text.Trim();
                if (string.IsNullOrEmpty(employeeId))
                {
                    UIHelper.ShowWarning("Load a valid employee before submitting leave.", "Leave Application");
                    return;
                }

                var request = new LeaveRequest
                {
                    EmployeeID = employeeId,
                    EmployeeName = txtName.Text.Trim(),
                    LeaveType = GetSelectedLeaveType(),
                    StartDate = dtpdatestart.Value.Date,
                    EndDate = dtpenddate.Value.Date,
                    Reason = groupBox1.Text, // Example
                    IsPaid = rdpay.Checked
                };

                statusLabel.Text = "Submitting application...";
                var result = await _leaveService.ApplyForLeaveAsync(request);

                if (result.Success)
                {
                    statusLabel.Text = result.Message;
                    UIHelper.ShowSuccess(result.Message, "Leave Application");
                    ClearForm();
                }
                else
                {
                    statusLabel.Text = "Submission failed.";
                    UIHelper.ShowError(result.Message, "Leave Application");
                }
            }
            catch (Exception ex) { UIHelper.ShowError(ex.Message, "Leave Application"); }
        }

        private string GetSelectedLeaveType()
        {
            if (rdoSick.Checked) return "Sick";
            if (rdoVacation.Checked) return "Vacation";
            if (rdoFuneral.Checked) return "Funeral";
            if (rdoPaternity.Checked) return "Paternity";
            if (rdoMaternity.Checked) return "Maternity";
            if (rdoAcidentOnDuty.Checked) return "Accident On Duty";
            return "Other";
        }

        private void ClearForm()
        {
            txtEmployeeId.Text = ""; txtName.Text = ""; txtdepartment.Text = ""; txtposition.Text = "";
            rdoSick.Checked = true; rdpay.Checked = true;
            dtpdatestart.Value = DateTime.Today; dtpenddate.Value = DateTime.Today;
            statusLabel.Text = "Ready.";
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearForm(); }

        // Designer-expected handlers
        private void guna2HtmlLabel1_Click(object sender, EventArgs e) { }
        private void txtName_TextChanged(object sender, EventArgs e) { }
        private void Label5_Click(object sender, EventArgs e) { }
        private void Label3_Click(object sender, EventArgs e) { }
        private void Label6_Click(object sender, EventArgs e) { }
        private void Label4_Click(object sender, EventArgs e) { }
        private void rdoAcidentOnDuty_CheckedChanged(object sender, EventArgs e) { }
        private void rdoFuneral_CheckedChanged(object sender, EventArgs e) { }
        private void rdoMaternity_CheckedChanged(object sender, EventArgs e) { }
        private void rdoPaternity_CheckedChanged(object sender, EventArgs e) { }
        private void rdoVacation_CheckedChanged(object sender, EventArgs e) { }
        private void rdoSick_CheckedChanged(object sender, EventArgs e) { }
        private void rdwPay_CheckedChanged(object sender, EventArgs e) { }
        private void rdpay_CheckedChanged(object sender, EventArgs e) { }
        private void dtpdatestart_ValueChanged(object sender, EventArgs e) { }
        private void gunaPictureBox1_Click(object sender, EventArgs e) { this.Close(); }
        private void gunaButton1_Click(object sender, EventArgs e) { SubmitLeave(); }
        private void gunaButton2_Click(object sender, EventArgs e) { new EmpleaveView().Show(); }
        private void studentsToolStripMenuItem_Click(object sender, EventArgs e) { OpenForm(new frmAddStd()); }
        private void employersToolStripMenuItem_Click(object sender, EventArgs e) { OpenForm(new frmEmployee()); }
        private void classToolStripMenuItem_Click(object sender, EventArgs e) { OpenForm(new frmClassAdmin()); }
        private void studentsToolStripMenuItem1_Click(object sender, EventArgs e) { OpenForm(new frmStdView()); }
        private void employersToolStripMenuItem1_Click(object sender, EventArgs e) { OpenForm(new frmEmpView()); }
        private void classToolStripMenuItem1_Click(object sender, EventArgs e) { OpenForm(new frmClassAdmin()); }
        private void makePaymentToolStripMenuItem_Click(object sender, EventArgs e) { OpenForm(new frmFessPayment()); }
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e) { OpenForm(new frmAbout()); }
        private void frmEmpLeave_Load(object sender, EventArgs e) { }

        private void OpenForm(Form form)
        {
            if (form == null) return;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Show();
            form.BringToFront();
        }
    }
}
