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
    public class frmEmployee : Form
    {
        private readonly EmployeeService _employeeService;
        private Label statusLabel;

        private static readonly System.Drawing.Color PageBackColor = UiTheme.Page;
        private static readonly System.Drawing.Color SurfaceColor = UiTheme.Surface;
        private static readonly System.Drawing.Color PrimaryColor = UiTheme.Navy;
        private static readonly System.Drawing.Color AccentColor = UiTheme.GoldSoft;
        private static readonly System.Drawing.Color GoldColor = UiTheme.Gold;
        private static readonly System.Drawing.Color TextColor = UiTheme.Text;
        private static readonly System.Drawing.Color MutedTextColor = UiTheme.Muted;
        private static readonly System.Drawing.Color BorderColor = UiTheme.Border;

        // Designer Fields
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem studentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adminstrationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem classToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem studentsToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem employersToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem adminstratorsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem classToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem makePaymentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem summaryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sendComplaintsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private Guna.UI2.WinForms.Guna2ComboBox CmbPs;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel10;
        private Guna.UI2.WinForms.Guna2DateTimePicker dateDOB;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel9;
        private Guna.UI2.WinForms.Guna2ComboBox cmbGN;
        private Guna.UI2.WinForms.Guna2ComboBox cmbDPT;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel12;
        private Guna.UI2.WinForms.Guna2Button upload;
        private Guna.UI2.WinForms.Guna2PictureBox emp_pic;
        private Guna.UI2.WinForms.Guna2TextBox txtFN;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel11;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel8;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel7;
        private Guna.UI2.WinForms.Guna2TextBox txtHT;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel6;
        private Guna.UI2.WinForms.Guna2TextBox txtRD;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private Guna.UI2.WinForms.Guna2TextBox txtCN;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2TextBox txtEMdID;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox2;
        private Guna.UI2.WinForms.Guna2ComboBox empRV;
        private Guna.UI2.WinForms.Guna2ComboBox empST;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox2;
        private Guna.UI2.WinForms.Guna2ComboBox empMD;
        private System.Windows.Forms.Label label11;
        private Guna.UI2.WinForms.Guna2DateTimePicker empdate;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2TextBox empSA;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel18;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel19;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel17;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel16;
        private Guna.UI2.WinForms.Guna2TextBox empCN;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel15;
        private Guna.UI2.WinForms.Guna2TextBox empEC;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel13;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI.WinForms.GunaButton btn_Update;
        private Guna.UI.WinForms.GunaButton btnDel;
        private Guna.UI.WinForms.GunaButton btnSave;
        private Guna.UI.WinForms.GunaButton btnNew;
        private Guna.UI.WinForms.GunaPanel gunaPanel2;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox1;
        private Guna.UI.WinForms.GunaButton pay;

        // Drag state variables
        private bool isDragging = false;
        private Point dragStartPoint;
        private Point formStartPoint;

        public frmEmployee()
        {
            InitializeComponent();
            
            // Initialize modern architecture
            var repository = new EmployeeRepository(AppConfig.ConnectionString);
            _employeeService = new EmployeeService(repository);

            BuildModernEmployeeView();
            EnableFormDragging();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1180, 800);
            this.Name = "frmEmployee";
            this.Text = "Employee Registration";
            this.Load += new System.EventHandler(this.frmEmployee_Load_1);
            this.ResumeLayout(false);
        }

        private void BuildModernEmployeeView()
        {
            SuspendLayout();
            Controls.Clear();
            Text = "Staff Registration";
            BackColor = PageBackColor;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1180, 720);

            PrepareInputs();

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4, ColumnCount = 1, BackColor = PageBackColor, Padding = new Padding(26, 22, 26, 18) };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

            root.Controls.Add(BuildHeader(), 0, 0);
            root.Controls.Add(BuildFormBody(), 0, 1);
            root.Controls.Add(BuildStatusBar(), 0, 2);
            root.Controls.Add(BuildActions(), 0, 3);

            Controls.Add(root);
            ResumeLayout(true);
        }

        private void PrepareInputs()
        {
            txtEMdID = new Guna.UI2.WinForms.Guna2TextBox { ReadOnly = true, FillColor = UiTheme.SurfaceAlt };
            txtFN = new Guna.UI2.WinForms.Guna2TextBox();
            txtCN = new Guna.UI2.WinForms.Guna2TextBox();
            txtRD = new Guna.UI2.WinForms.Guna2TextBox();
            txtHT = new Guna.UI2.WinForms.Guna2TextBox();
            empSA = new Guna.UI2.WinForms.Guna2TextBox();
            empEC = new Guna.UI2.WinForms.Guna2TextBox();
            empCN = new Guna.UI2.WinForms.Guna2TextBox();
            cmbGN = new Guna.UI2.WinForms.Guna2ComboBox();
            cmbDPT = new Guna.UI2.WinForms.Guna2ComboBox();
            CmbPs = new Guna.UI2.WinForms.Guna2ComboBox();
            empMD = new Guna.UI2.WinForms.Guna2ComboBox();
            empST = new Guna.UI2.WinForms.Guna2ComboBox();
            empRV = new Guna.UI2.WinForms.Guna2ComboBox();
            dateDOB = new Guna.UI2.WinForms.Guna2DateTimePicker();
            empdate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            emp_pic = new Guna.UI2.WinForms.Guna2PictureBox { SizeMode = PictureBoxSizeMode.Zoom, BackColor = AccentColor };
            upload = new Guna.UI2.WinForms.Guna2Button { Text = "Upload Photo", FillColor = GoldColor, ForeColor = TextColor, Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold) };

            foreach (Control control in new Control[] { txtEMdID, txtFN, txtCN, txtRD, txtHT, empSA, empEC, empCN, cmbGN, cmbDPT, CmbPs, empMD, empST, empRV, dateDOB, empdate })
            {
                StyleInput(control);
            }

            cmbGN.Items.AddRange(AppConfig.GenderOptions); cmbGN.SelectedIndex = 0;
            cmbDPT.Items.AddRange(new[] { "ACADEMIC", "ADMIN", "ACCOUNTING", "SECURITY", "KITCHEN", "MAINTENANCE" }); cmbDPT.SelectedIndex = 0;
            CmbPs.Items.AddRange(new[] { "TEACHER", "HEADMASTER", "ACCOUNTANT", "ADMINISTRATOR", "CLERK", "WARDEN" }); CmbPs.SelectedIndex = 0;
            empMD.Items.AddRange(new[] { "FULL-TIME", "PART-TIME", "CONTRACT" }); empMD.SelectedIndex = 0;
            empST.Items.AddRange(new[] { "ACTIVE", "IN-ACTIVE" }); empST.SelectedIndex = 0;
            empRV.Items.AddRange(new[] { "OUTSTANDING", "EXCELLENT", "GOOD", "AVERAGE", "POOR" }); empRV.SelectedIndex = 0;
            dateDOB.Value = DateTime.Today.AddYears(-25);
            empdate.Value = DateTime.Today;
        }

        private void StyleInput(Control control)
        {
            control.Font = new Font("Segoe UI", 10F);
            if (control is Guna.UI2.WinForms.Guna2TextBox tb) { tb.FillColor = SurfaceColor; tb.BorderColor = BorderColor; tb.BorderRadius = 4; tb.Height = 36; }
            if (control is Guna.UI2.WinForms.Guna2ComboBox cb) { cb.FillColor = SurfaceColor; cb.BorderColor = BorderColor; cb.BorderRadius = 4; cb.Height = 36; }
            if (control is Guna.UI2.WinForms.Guna2DateTimePicker dt) { dt.FillColor = SurfaceColor; dt.BorderColor = BorderColor; dt.BorderRadius = 4; dt.Height = 36; }
        }

        private Control BuildHeader()
        {
            var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = PageBackColor };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66)); header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            var titleBlock = new Panel { Dock = DockStyle.Fill };
            titleBlock.Controls.Add(new Label { Dock = DockStyle.Top, Height = 38, Text = "Staff Registration", ForeColor = TextColor, Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft });
            titleBlock.Controls.Add(new Label { Dock = DockStyle.Bottom, Height = 28, Text = "Manage employee records, roles, and employment details", ForeColor = MutedTextColor, Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleLeft });
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 12, 0, 0) };
            actions.Controls.Add(CreatePrimaryButton("View List", () => { Close(); new frmEmpView().Show(); }));
            actions.Controls.Add(CreateSecondaryButton("Dashboard", () => { Close(); new frmDashboard().Show(); }));
            header.Controls.Add(titleBlock, 0, 0); header.Controls.Add(actions, 1, 0);
            return header;
        }

        private Control BuildFormBody()
        {
            var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = PageBackColor };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72)); body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
            var detailsStack = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Margin = new Padding(0, 0, 14, 0) };
            detailsStack.RowStyles.Add(new RowStyle(SizeType.Percent, 50)); detailsStack.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            var pnlPersonal = CreateSurfacePanel(new Padding(24), new Padding(0, 0, 0, 14));
            var layPersonal = CreateSectionLayout("Personal Information", 5, 2);
            layPersonal.Controls.Add(CreateField("Employee ID", txtEMdID), 0, 1); layPersonal.Controls.Add(CreateField("Full Name", txtFN), 1, 1);
            layPersonal.Controls.Add(CreateField("Birth Date", dateDOB), 0, 2); layPersonal.Controls.Add(CreateField("Gender", cmbGN), 1, 2);
            layPersonal.Controls.Add(CreateField("Contact", txtCN), 0, 3); layPersonal.Controls.Add(CreateField("Department", cmbDPT), 1, 3);
            layPersonal.Controls.Add(CreateField("Position", CmbPs), 0, 4); layPersonal.Controls.Add(CreateField("Home Town", txtHT), 1, 4);
            pnlPersonal.Controls.Add(layPersonal);

            var pnlEmployment = CreateSurfacePanel(new Padding(24), Padding.Empty);
            var layEmployment = CreateSectionLayout("Employment Details", 5, 2);
            layEmployment.Controls.Add(CreateField("Emp Date", empdate), 0, 1); layEmployment.Controls.Add(CreateField("Emp Mode", empMD), 1, 1);
            layEmployment.Controls.Add(CreateField("Salary (GHS)", empSA), 0, 2); layEmployment.Controls.Add(CreateField("Status", empST), 1, 2);
            layEmployment.Controls.Add(CreateField("Emergency Contact", empEC), 0, 3); layEmployment.Controls.Add(CreateField("Contact Person", empCN), 1, 3);
            layEmployment.Controls.Add(CreateField("Performance Review", empRV), 0, 4); layEmployment.SetColumnSpan(layEmployment.GetControlFromPosition(0, 4), 2);
            pnlEmployment.Controls.Add(layEmployment);

            detailsStack.Controls.Add(pnlPersonal, 0, 0); detailsStack.Controls.Add(pnlEmployment, 0, 1);

            var pnlPhoto = CreateSurfacePanel(new Padding(24), Padding.Empty);
            var layPhoto = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
            layPhoto.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); layPhoto.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layPhoto.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            layPhoto.Controls.Add(new Label { Text = "Staff Photo", Font = new Font("Segoe UI Semibold", 14), ForeColor = TextColor }, 0, 0);
            layPhoto.Controls.Add(emp_pic, 0, 1);
            upload.Click += upload_Click; layPhoto.Controls.Add(upload, 0, 2);
            pnlPhoto.Controls.Add(layPhoto);

            body.Controls.Add(detailsStack, 0, 0); body.Controls.Add(pnlPhoto, 1, 0);
            return body;
        }

        private Panel CreateSurfacePanel(Padding p, Padding m) { return new Panel { Dock = DockStyle.Fill, BackColor = SurfaceColor, Padding = p, Margin = m }; }
        private TableLayoutPanel CreateSectionLayout(string t, int r, int c) { var l = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = r, ColumnCount = c }; l.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); for (int i=1; i<r; i++) l.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); for (int i=0; i<c; i++) l.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); l.Controls.Add(new Label { Text = t, Font = new Font("Segoe UI Semibold", 14), ForeColor = TextColor, AutoSize = true }, 0, 0); return l; }
        private Control CreateField(string l, Control i) { var p = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, Padding = new Padding(0, 0, 10, 5) }; p.RowStyles.Add(new RowStyle(SizeType.Absolute, 20)); p.Controls.Add(new Label { Text = l, Font = new Font("Segoe UI", 9), ForeColor = MutedTextColor, AutoSize = true }, 0, 0); i.Dock = DockStyle.Fill; p.Controls.Add(i, 0, 1); return p; }
        private Control BuildStatusBar() { statusLabel = new Label { Dock = DockStyle.Fill, ForeColor = MutedTextColor, Font = new Font("Segoe UI", 9), Text = "Ready." }; return statusLabel; }
        private Control BuildActions() { var a = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 }; for (int i=0; i<4; i++) a.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120)); a.Controls.Add(CreateSecondaryButton("New", async () => await NewEmployee()), 0, 0); a.Controls.Add(CreatePrimaryButton("Save", SaveEmployee), 1, 0); a.Controls.Add(CreateSecondaryButton("Update", UpdateEmployee), 2, 0); a.Controls.Add(CreateDangerButton("Delete", DeleteEmployee), 3, 0); return a; }

        private Button CreatePrimaryButton(string t, Action a) { var b = CreateButton(t, a); b.BackColor = PrimaryColor; b.ForeColor = Color.White; return b; }
        private Button CreateSecondaryButton(string t, Action a) { var b = CreateButton(t, a); b.BackColor = SurfaceColor; b.ForeColor = TextColor; return b; }
        private Button CreateDangerButton(string t, Action a) { var b = CreateButton(t, a); b.BackColor = SurfaceColor; b.ForeColor = Color.Firebrick; return b; }
        private Button CreateButton(string t, Action a) { var b = new Button { Dock = DockStyle.Fill, Text = t, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand }; b.Click += (s, e) => a(); return b; }

        private async void frmEmployee_Load_1(object sender, EventArgs e) { await SetNextEmployeeId(); }
        private async System.Threading.Tasks.Task SetNextEmployeeId() { try { txtEMdID.Text = await _employeeService.GenerateNextEmployeeIdAsync(); statusLabel.Text = "Ready for a new registration."; } catch (Exception ex) { UIHelper.ShowError(ex.Message, "Staff Registration"); } }

        public void upload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog { Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try { using (Image img = Image.FromFile(dialog.FileName)) { emp_pic.Image = new Bitmap(img); } statusLabel.Text = "Photo selected."; }
                    catch (Exception ex) { UIHelper.ShowWarning(ex.Message, "Staff Registration"); }
                }
            }
        }

        private Employee MapFormToEmployee()
        {
            decimal.TryParse(empSA.Text, out decimal salary);
            return new Employee { EmployeeID = txtEMdID.Text, FullName = txtFN.Text.Trim(), DateOfBirth = dateDOB.Value.Date, Gender = cmbGN.Text.Trim(), Contact = txtCN.Text.Trim(), Residence = txtRD.Text.Trim(), HomeTown = txtHT.Text.Trim(), Department = cmbDPT.Text.Trim(), Position = CmbPs.Text.Trim(), EmploymentDate = empdate.Value.Date, EmploymentMode = empMD.Text.Trim(), Status = empST.Text.Trim(), Salary = salary, PerformanceReview = empRV.Text.Trim(), EmergencyContact = empEC.Text.Trim(), EmergencyContactPerson = empCN.Text.Trim(), ProfilePhoto = ImageHelper.ImageToBytes(emp_pic.Image) };
        }

        private async void SaveEmployee()
        {
            statusLabel.Text = "Saving employee...";
            var result = await _employeeService.AddEmployeeAsync(MapFormToEmployee());
            if (result.Success) { statusLabel.Text = result.Message; UIHelper.ShowSuccess(result.Message, "Staff Registration"); }
            else { statusLabel.Text = "Save failed."; UIHelper.ShowWarning(result.Message, "Staff Registration"); }
        }

        private async void UpdateEmployee()
        {
            if (string.IsNullOrWhiteSpace(txtEMdID.Text)) return;
            statusLabel.Text = "Updating employee...";
            var result = await _employeeService.UpdateEmployeeAsync(MapFormToEmployee());
            if (result.Success) { statusLabel.Text = result.Message; UIHelper.ShowSuccess(result.Message, "Staff Registration"); }
            else { statusLabel.Text = "Update failed."; UIHelper.ShowWarning(result.Message, "Staff Registration"); }
        }

        private async void DeleteEmployee()
        {
            if (string.IsNullOrWhiteSpace(txtEMdID.Text)) return;
            if (UIHelper.ShowConfirmation("Delete this employee record?", "Confirm Delete") != DialogResult.Yes) return;
            statusLabel.Text = "Deleting record...";
            var result = await _employeeService.DeleteEmployeeAsync(txtEMdID.Text);
            if (result.Success) { statusLabel.Text = result.Message; UIHelper.ShowSuccess(result.Message, "Staff Registration"); await NewEmployee(); }
            else { statusLabel.Text = "Delete failed."; UIHelper.ShowWarning(result.Message, "Staff Registration"); }
        }

        private async System.Threading.Tasks.Task NewEmployee()
        {
            foreach (var tb in new[] { txtFN, txtCN, txtRD, txtHT, empSA, empEC, empCN }) tb.Text = "";
            cmbGN.SelectedIndex = 0; cmbDPT.SelectedIndex = 0; CmbPs.SelectedIndex = 0; empMD.SelectedIndex = 0; empST.SelectedIndex = 0; empRV.SelectedIndex = 0;
            dateDOB.Value = DateTime.Today.AddYears(-25); empdate.Value = DateTime.Today; emp_pic.Image = null;
            await SetNextEmployeeId();
        }

        // Designer stubs
        private void btnSave_Click_1(object sender, EventArgs e) { SaveEmployee(); }
        private void btn_Update_Click(object sender, EventArgs e) { UpdateEmployee(); }
        private void btnDel_Click(object sender, EventArgs e) { DeleteEmployee(); }
        private void btnNew_Click(object sender, EventArgs e) { _ = NewEmployee(); }
        private void pay_Click(object sender, EventArgs e) { Close(); new frmEmpView().Show(); }
        private void gunaPictureBox1_Click(object sender, EventArgs e) { Application.Exit(); }
        private void gunaPictureBox2_Click(object sender, EventArgs e) { WindowState = FormWindowState.Minimized; }
        private void gunaPictureBox3_Click(object sender, EventArgs e) { WindowState = FormWindowState.Minimized; }

        private void EnableFormDragging()
        {
            this.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { isDragging = true; dragStartPoint = e.Location; formStartPoint = this.Location; } };
            this.MouseMove += (s, e) => { if (isDragging) { Point p = PointToScreen(e.Location); Location = new Point(p.X - dragStartPoint.X, p.Y - dragStartPoint.Y); } };
            this.MouseUp += (s, e) => { isDragging = false; };
        }
    }
}
