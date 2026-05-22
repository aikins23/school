using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using kingdom_Preparatory_School_Management_System.Common;
using kingdom_Preparatory_School_Management_System.Data;
using kingdom_Preparatory_School_Management_System.Services;
using kingdom_Preparatory_School_Management_System.Models;

namespace kingdom_Preparatory_School_Management_System
{
    public class frmLeaveDetails : Form
    {
        private readonly LeaveService _leaveService;
        private readonly LeaveRequest request;
        private Label lblInfo;
        private ComboBox comboStatus;

        private static readonly System.Drawing.Color Navy = UiTheme.Navy;

        // Designer fields
        private System.Windows.Forms.MenuStrip menuStrip1;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox2;
        private RadioButton rdoSick;
        private RadioButton rdoVacation;
        private RadioButton rdoMaternity;
        private RadioButton rdoAcidentOnDuty;

        public frmLeaveDetails() : this(new LeaveRequest { Status = "PENDING" }) { }

        public frmLeaveDetails(LeaveRequest request)
        {
            InitializeComponent();
            this.request = request;
            var repo = new LeaveRepository(AppConfig.ConnectionString);
            _leaveService = new LeaveService(repo);
            
            BuildLayout();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(500, 400);
            this.Name = "frmLeaveDetails";
            this.Text = "Leave Request Details";
            this.ResumeLayout(false);
        }

        private void BuildLayout()
        {
            SuspendLayout();
            BackColor = Color.White;
            StartPosition = FormStartPosition.CenterParent;

            var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
            
            lblInfo = new Label { Dock = DockStyle.Top, Height = 100, Font = new Font("Segoe UI", 11) };
            
            comboStatus = new ComboBox { Dock = DockStyle.Top, Height = 36, DropDownStyle = ComboBoxStyle.DropDownList };
            comboStatus.Items.AddRange(new object[] { "PENDING", "APPROVED", "REJECTED" });

            var btnUpdate = new Guna.UI.WinForms.GunaButton { Text = "Update Status", BaseColor = Navy, ForeColor = Color.White, Dock = DockStyle.Bottom, Height = 45 };
            btnUpdate.Click += async (s, e) => {
                var result = await _leaveService.UpdateLeaveStatusAsync(request, comboStatus.Text);
                if (result.Success)
                {
                    UIHelper.ShowSuccess("Status updated.", "Leave Details");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else UIHelper.ShowError(result.Message, "Leave Details");
            };

            pnl.Controls.Add(btnUpdate);
            pnl.Controls.Add(comboStatus);
            pnl.Controls.Add(new Label { Text = "Change Status:", Dock = DockStyle.Top, Height = 30 });
            pnl.Controls.Add(lblInfo);
            pnl.Controls.Add(new Label { Text = "Application Details", Font = new Font("Segoe UI", 16, FontStyle.Bold), Dock = DockStyle.Top, Height = 50 });

            this.Controls.Add(pnl);
            ResumeLayout(true);
        }

        private void LoadData()
        {
            lblInfo.Text = $"Employee: {request.EmployeeName}\nID: {request.EmployeeID}\nCurrent Status: {request.Status}";
            comboStatus.Text = request.Status;
        }

        // Designer stubs
        private void studentsToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void employersToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void classToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void studentsToolStripMenuItem1_Click(object sender, EventArgs e) { }
        private void employersToolStripMenuItem1_Click(object sender, EventArgs e) { }
        private void classToolStripMenuItem1_Click(object sender, EventArgs e) { }
        private void makePaymentToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void toolStripMenuItem1_Click(object sender, EventArgs e) { }
        private void toolStripMenuItem2_Click(object sender, EventArgs e) { }
        private void gunaPictureBox2_Click(object sender, EventArgs e) { this.Close(); }
    }
}
