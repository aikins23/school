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
    public class frmAddStd : Form
    {
        private readonly StudentService _studentService;
        private Label statusLabel;

        private static readonly System.Drawing.Color PageBackColor = UiTheme.Page;
        private static readonly System.Drawing.Color SurfaceColor = UiTheme.Surface;
        private static readonly System.Drawing.Color PrimaryColor = UiTheme.Navy;
        private static readonly System.Drawing.Color AccentColor = UiTheme.GoldSoft;
        private static readonly System.Drawing.Color GoldColor = UiTheme.Gold;
        private static readonly System.Drawing.Color DangerColor = System.Drawing.Color.FromArgb(190, 18, 60);
        private static readonly System.Drawing.Color TextColor = UiTheme.Text;
        private static readonly System.Drawing.Color MutedTextColor = UiTheme.Muted;
        private static readonly System.Drawing.Color BorderColor = UiTheme.Border;

        // Designer Fields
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
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private System.Windows.Forms.PictureBox std_pic;
        private Guna.UI2.WinForms.Guna2ComboBox cmbGN;
        private Guna.UI2.WinForms.Guna2ComboBox cmbCID;
        private Guna.UI2.WinForms.Guna2DateTimePicker dateDOB;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel12;
        private Guna.UI2.WinForms.Guna2Button upload;
        private Guna.UI2.WinForms.Guna2TextBox txtFN;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel11;
        private Guna.UI2.WinForms.Guna2TextBox txtLN;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel10;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel9;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel8;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel7;
        private Guna.UI2.WinForms.Guna2TextBox txtHT;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel6;
        private Guna.UI2.WinForms.Guna2TextBox txtRD;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private Guna.UI2.WinForms.Guna2TextBox txtAG;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2TextBox txtEM;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2TextBox txtStdID;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel4;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel5;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel6;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox2;
        private Guna.UI2.WinForms.Guna2DateTimePicker dateAD;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox2;
        private System.Windows.Forms.Label label11;
        private Guna.UI2.WinForms.Guna2TextBox txtGN;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel17;
        private Guna.UI2.WinForms.Guna2TextBox txtGE;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel16;
        private Guna.UI2.WinForms.Guna2TextBox txtGL;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel15;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel14;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel13;
        private Guna.UI.WinForms.GunaPanel gunaPanel1;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox1;
        private Guna.UI.WinForms.GunaButton gunaButton1;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI.WinForms.GunaButton btn_Update;
        private Guna.UI.WinForms.GunaButton btnDel;
        private Guna.UI.WinForms.GunaButton btnSave;
        private Guna.UI.WinForms.GunaButton btnNew;
        private Guna.UI.WinForms.GunaButton pay;
        public Guna.UI2.WinForms.Guna2TextBox txtEC;

        // Drag state variables
        private bool isDragging = false;
        private Point dragStartPoint;
        private Point formStartPoint;

        public frmAddStd()
        {
            InitializeComponent();
            
            // Initialize modern architecture
            var studentRepository = new StudentRepository(AppConfig.ConnectionString);
            var feeRepository = new FeeRepository(AppConfig.ConnectionString);
            _studentService = new StudentService(studentRepository, feeRepository);

            BuildModernAdmissionView();
            EnableFormDragging();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1180, 800);
            this.Name = "frmAddStd";
            this.Text = "Student Admission";
            this.Load += new System.EventHandler(this.frmAddStd_Load);
            this.ResumeLayout(false);
        }

        private void BuildModernAdmissionView()
        {
            SuspendLayout();
            Controls.Clear();
            Text = "Student Admission";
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
            txtStdID = new Guna.UI2.WinForms.Guna2TextBox { ReadOnly = true, FillColor = UiTheme.SurfaceAlt };
            txtFN = new Guna.UI2.WinForms.Guna2TextBox();
            txtLN = new Guna.UI2.WinForms.Guna2TextBox();
            txtEM = new Guna.UI2.WinForms.Guna2TextBox();
            txtHT = new Guna.UI2.WinForms.Guna2TextBox();
            txtRD = new Guna.UI2.WinForms.Guna2TextBox();
            txtAG = new Guna.UI2.WinForms.Guna2TextBox();
            txtEC = new Guna.UI2.WinForms.Guna2TextBox();
            txtGN = new Guna.UI2.WinForms.Guna2TextBox();
            txtGE = new Guna.UI2.WinForms.Guna2TextBox();
            txtGL = new Guna.UI2.WinForms.Guna2TextBox();
            cmbGN = new Guna.UI2.WinForms.Guna2ComboBox();
            cmbCID = new Guna.UI2.WinForms.Guna2ComboBox();
            dateDOB = new Guna.UI2.WinForms.Guna2DateTimePicker();
            dateAD = new Guna.UI2.WinForms.Guna2DateTimePicker();
            std_pic = new PictureBox { SizeMode = PictureBoxSizeMode.Zoom, BackColor = AccentColor };
            upload = new Guna.UI2.WinForms.Guna2Button { Text = "Upload Photo", FillColor = GoldColor, ForeColor = TextColor, Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold) };

            foreach (Control control in new Control[] { txtStdID, txtFN, txtLN, txtEM, txtHT, txtRD, txtAG, txtEC, txtGN, txtGE, txtGL, cmbGN, cmbCID, dateDOB, dateAD })
            {
                StyleInput(control);
            }

            cmbGN.Items.AddRange(AppConfig.GenderOptions);
            cmbGN.SelectedIndex = 0;
            cmbCID.Items.AddRange(AppConfig.ClassNames);
            cmbCID.SelectedIndex = 0;
            dateDOB.Value = DateTime.Today.AddYears(-5);
            dateAD.Value = DateTime.Today;
        }

        private void StyleInput(Control control)
        {
            control.Font = new Font("Segoe UI", 10F);
            if (control is Guna.UI2.WinForms.Guna2TextBox tb) { tb.FillColor = SurfaceColor; tb.BorderColor = BorderColor; tb.FocusedState.BorderColor = GoldColor; tb.BorderRadius = 4; tb.Height = 36; }
            if (control is Guna.UI2.WinForms.Guna2ComboBox cb) { cb.FillColor = SurfaceColor; cb.BorderColor = BorderColor; cb.BorderRadius = 4; cb.Height = 36; }
            if (control is Guna.UI2.WinForms.Guna2DateTimePicker dt) { dt.FillColor = SurfaceColor; dt.BorderColor = BorderColor; dt.BorderRadius = 4; dt.Height = 36; }
        }

        private Control BuildHeader()
        {
            var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = PageBackColor };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));

            var titleBlock = new Panel { Dock = DockStyle.Fill, BackColor = PageBackColor };
            titleBlock.Controls.Add(new Label { Dock = DockStyle.Top, Height = 38, Text = "Student Admission", ForeColor = TextColor, Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft });
            titleBlock.Controls.Add(new Label { Dock = DockStyle.Bottom, Height = 28, Text = "Register learners and setup fee records", ForeColor = MutedTextColor, Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleLeft });

            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, BackColor = PageBackColor, Padding = new Padding(0, 12, 0, 0) };
            actions.Controls.Add(CreatePrimaryButton("View List", () => { Close(); new frmStdView().Show(); }));
            actions.Controls.Add(CreateSecondaryButton("Dashboard", () => { Close(); new frmDashboard().Show(); }));

            header.Controls.Add(titleBlock, 0, 0);
            header.Controls.Add(actions, 1, 0);
            return header;
        }

        private Control BuildFormBody()
        {
            var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, BackColor = PageBackColor };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));

            var detailsStack = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = PageBackColor, Margin = new Padding(0, 0, 14, 0) };
            detailsStack.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            detailsStack.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
            
            var pnlPersonal = CreateSurfacePanel(new Padding(24), new Padding(0, 0, 0, 14));
            var layPersonal = CreateSectionLayout("Personal Details", 6, 2);
            layPersonal.Controls.Add(CreateField("ID", txtStdID), 0, 1); layPersonal.Controls.Add(CreateField("Class", cmbCID), 1, 1);
            layPersonal.Controls.Add(CreateField("First Name", txtFN), 0, 2); layPersonal.Controls.Add(CreateField("Last Name", txtLN), 1, 2);
            layPersonal.Controls.Add(CreateField("Birth Date", dateDOB), 0, 3); layPersonal.Controls.Add(CreateField("Gender", cmbGN), 1, 3);
            layPersonal.Controls.Add(CreateField("Email", txtEM), 0, 4); layPersonal.Controls.Add(CreateField("Contact", txtEC), 1, 4);
            layPersonal.Controls.Add(CreateField("Home Town", txtHT), 0, 5); layPersonal.Controls.Add(CreateField("Residence", txtRD), 1, 5);
            pnlPersonal.Controls.Add(layPersonal);

            var pnlGuardian = CreateSurfacePanel(new Padding(24), Padding.Empty);
            var layGuardian = CreateSectionLayout("Guardian Info", 4, 2);
            layGuardian.Controls.Add(CreateField("Name", txtGN), 0, 1); layGuardian.Controls.Add(CreateField("Email", txtGE), 1, 1);
            layGuardian.Controls.Add(CreateField("Location", txtGL), 0, 2); layGuardian.Controls.Add(CreateField("Adm Date", dateAD), 1, 2);
            layGuardian.Controls.Add(CreateField("Medical Notes", txtAG), 0, 3); layGuardian.SetColumnSpan(layGuardian.GetControlFromPosition(0, 3), 2);
            pnlGuardian.Controls.Add(layGuardian);

            detailsStack.Controls.Add(pnlPersonal, 0, 0);
            detailsStack.Controls.Add(pnlGuardian, 0, 1);

            var pnlPhoto = CreateSurfacePanel(new Padding(24), Padding.Empty);
            var layPhoto = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1 };
            layPhoto.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); layPhoto.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layPhoto.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            layPhoto.Controls.Add(new Label { Text = "Photo", Font = new Font("Segoe UI Semibold", 14), ForeColor = TextColor }, 0, 0);
            layPhoto.Controls.Add(std_pic, 0, 1);
            upload.Click += upload_Click; layPhoto.Controls.Add(upload, 0, 2);
            pnlPhoto.Controls.Add(layPhoto);

            body.Controls.Add(detailsStack, 0, 0);
            body.Controls.Add(pnlPhoto, 1, 0);
            return body;
        }

        private Panel CreateSurfacePanel(Padding p, Padding m) { return new Panel { Dock = DockStyle.Fill, BackColor = SurfaceColor, Padding = p, Margin = m }; }
        private TableLayoutPanel CreateSectionLayout(string t, int r, int c) { var l = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = r, ColumnCount = c }; l.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); for (int i=1; i<r; i++) l.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); for (int i=0; i<c; i++) l.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); l.Controls.Add(new Label { Text = t, Font = new Font("Segoe UI Semibold", 14), ForeColor = TextColor, AutoSize = true }, 0, 0); return l; }
        private Control CreateField(string l, Control i) { var p = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, Padding = new Padding(0, 0, 10, 5) }; p.RowStyles.Add(new RowStyle(SizeType.Absolute, 20)); p.Controls.Add(new Label { Text = l, Font = new Font("Segoe UI", 9), ForeColor = MutedTextColor, AutoSize = true }, 0, 0); i.Dock = DockStyle.Fill; p.Controls.Add(i, 0, 1); return p; }
        private Control BuildStatusBar() { statusLabel = new Label { Dock = DockStyle.Fill, ForeColor = MutedTextColor, Font = new Font("Segoe UI", 9), Text = "Ready." }; return statusLabel; }
        private Control BuildActions() { var a = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 }; for (int i=0; i<4; i++) a.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120)); a.Controls.Add(CreateSecondaryButton("New", async () => await NewStudent()), 0, 0); a.Controls.Add(CreatePrimaryButton("Save", SaveStudent), 1, 0); a.Controls.Add(CreateSecondaryButton("Update", UpdateStudent), 2, 0); a.Controls.Add(CreateDangerButton("Roll Out", RollOutStudent), 3, 0); return a; }

        private Button CreatePrimaryButton(string t, Action a) { var b = CreateButton(t, a); b.BackColor = PrimaryColor; b.ForeColor = Color.White; return b; }
        private Button CreateSecondaryButton(string t, Action a) { var b = CreateButton(t, a); b.BackColor = SurfaceColor; b.ForeColor = TextColor; return b; }
        private Button CreateDangerButton(string t, Action a) { var b = CreateButton(t, a); b.BackColor = SurfaceColor; b.ForeColor = DangerColor; return b; }
        private Button CreateButton(string t, Action a) { var b = new Button { Dock = DockStyle.Fill, Text = t, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand }; b.Click += (s, e) => a(); return b; }

        private async void frmAddStd_Load(object sender, EventArgs e) { await SetNextStudentId(); }
        private async System.Threading.Tasks.Task SetNextStudentId() { try { txtStdID.Text = await _studentService.GenerateNextStudentIdAsync(); statusLabel.Text = "Ready for a new admission."; } catch (Exception ex) { UIHelper.ShowError(ex.Message, "Student Admission"); } }

        public void upload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog { Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try { using (Image img = Image.FromFile(dialog.FileName)) { std_pic.Image = new Bitmap(img); } statusLabel.Text = "Photo selected."; }
                    catch (Exception ex) { UIHelper.ShowWarning(ex.Message, "Student Admission"); }
                }
            }
        }

        private Student MapFormToStudent()
        {
            return new Student { StudentID = txtStdID.Text, FirstName = txtFN.Text.Trim(), LastName = txtLN.Text.Trim(), DateOfBirth = dateDOB.Value.Date, Gender = cmbGN.Text.Trim(), Email = txtEM.Text.Trim(), ClassID = cmbCID.Text.Trim(), HomeTown = txtHT.Text.Trim(), Residence = txtRD.Text.Trim(), Allergies = txtAG.Text.Trim(), EmergencyContact = txtEC.Text.Trim(), GuardianName = txtGN.Text.Trim(), GuardianEmail = txtGE.Text.Trim(), GuardianLocation = txtGL.Text.Trim(), AdmissionDate = dateAD.Value.Date, ProfilePhoto = ImageHelper.ImageToBytes(std_pic.Image) };
        }

        private async void SaveStudent()
        {
            statusLabel.Text = "Saving student...";
            var result = await _studentService.AddStudentAsync(MapFormToStudent());
            if (result.Success) { statusLabel.Text = result.Message; UIHelper.ShowSuccess(result.Message, "Student Admission"); }
            else { statusLabel.Text = "Save failed."; UIHelper.ShowWarning(result.Message, "Student Admission"); }
        }

        private async void UpdateStudent()
        {
            if (string.IsNullOrWhiteSpace(txtStdID.Text)) return;
            statusLabel.Text = "Updating student...";
            var result = await _studentService.UpdateStudentAsync(MapFormToStudent());
            if (result.Success) { statusLabel.Text = result.Message; UIHelper.ShowSuccess(result.Message, "Student Admission"); }
            else { statusLabel.Text = "Update failed."; UIHelper.ShowWarning(result.Message, "Student Admission"); }
        }

        private async void RollOutStudent()
        {
            if (string.IsNullOrWhiteSpace(txtStdID.Text)) return;
            if (UIHelper.ShowConfirmation("Roll out this student?", "Confirm Roll Out") != DialogResult.Yes) return;
            statusLabel.Text = "Rolling out student...";
            var result = await _studentService.DeleteStudentAsync(txtStdID.Text);
            if (result.Success) { statusLabel.Text = result.Message; UIHelper.ShowSuccess(result.Message, "Student Admission"); await NewStudent(); }
            else { statusLabel.Text = "Roll out failed."; UIHelper.ShowWarning(result.Message, "Student Admission"); }
        }

        private async System.Threading.Tasks.Task NewStudent()
        {
            foreach (var tb in new[] { txtFN, txtLN, txtEM, txtHT, txtRD, txtAG, txtEC, txtGN, txtGE, txtGL }) tb.Text = "";
            cmbGN.SelectedIndex = 0; cmbCID.SelectedIndex = 0; dateDOB.Value = DateTime.Today.AddYears(-5); dateAD.Value = DateTime.Today; std_pic.Image = null;
            await SetNextStudentId();
        }

        // Designer stubs
        private void btnNew_Click(object sender, EventArgs e) { _ = NewStudent(); }
        private void btnSave_Click_1(object sender, EventArgs e) { SaveStudent(); }
        private void btn_Update_Click(object sender, EventArgs e) { UpdateStudent(); }
        private void btnDel_Click(object sender, EventArgs e) { RollOutStudent(); }
        private void gunaButton1_Click(object sender, EventArgs e) { Close(); new frmStdView().Show(); }
        private void gunaPictureBox1_Click(object sender, EventArgs e) { this.Close(); }
        private void gunaPictureBox2_Click(object sender, EventArgs e) { WindowState = FormWindowState.Minimized; }
        private void gunaPictureBox3_Click(object sender, EventArgs e) { WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized; }
        private void studentsToolStripMenuItem_Click(object sender, EventArgs e) { new frmAddStd().Show(); }
        private void employersToolStripMenuItem_Click(object sender, EventArgs e) { new frmEmployee().Show(); }
        private void classToolStripMenuItem_Click(object sender, EventArgs e) { new EXAMS().Show(); }
        private void studentsToolStripMenuItem1_Click(object sender, EventArgs e) { new frmStdView().Show(); }
        private void employersToolStripMenuItem1_Click(object sender, EventArgs e) { new frmEmpView().Show(); }
        private void makePaymentToolStripMenuItem_Click(object sender, EventArgs e) { new frmFessPayment().Show(); }
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e) { new frmAbout().Show(); }

        private void EnableFormDragging()
        {
            this.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { isDragging = true; dragStartPoint = e.Location; formStartPoint = this.Location; } };
            this.MouseMove += (s, e) => { if (isDragging) { Point p = PointToScreen(e.Location); Location = new Point(p.X - dragStartPoint.X, p.Y - dragStartPoint.Y); } };
            this.MouseUp += (s, e) => { isDragging = false; };
        }
    }
}
