using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI.WinForms;
using Guna.UI2.WinForms;
using kingdom_Preparatory_School_Management_System.Common;
using kingdom_Preparatory_School_Management_System.Services;

namespace kingdom_Preparatory_School_Management_System
{
    public class frmlogin : Form
    {
        private Label statusLabel;
        private Guna2TextBox TXTUser;
        private Guna2TextBox TXTPass;
        private GunaButton BTN_Login;
        private CheckBox Check;
        private Label lab_Register;

        public frmlogin()
        {
            InitializeComponent();
            ApplyModernStyles();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 560);
            this.Name = "frmlogin";
            this.Text = "Login - Kingdom Preparatory School";
            this.Load += new System.EventHandler(this.frmlogin_Load);
            this.ResumeLayout(false);
        }

        private void ApplyModernStyles()
        {
            this.Controls.Clear();
            this.BackColor = System.Drawing.Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Simplified manual UI building for robustness
            var root = new Panel { Dock = DockStyle.Fill };
            
            var leftPnl = new Panel { Dock = DockStyle.Left, Width = 400, BackColor = System.Drawing.Color.FromArgb(17, 35, 58) };
            var lblTitle = new Label { Text = "KPS ADMIN", ForeColor = System.Drawing.Color.White, Font = new Font("Segoe UI", 24, FontStyle.Bold), AutoSize = true, Location = new Point(50, 200) };
            leftPnl.Controls.Add(lblTitle);

            var rightPnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(40) };
            
            TXTUser = new Guna2TextBox { PlaceholderText = "Username", Dock = DockStyle.Top, Height = 40, Margin = new Padding(0, 0, 0, 20) };
            TXTPass = new Guna2TextBox { PlaceholderText = "Password", PasswordChar = '*', Dock = DockStyle.Top, Height = 40, Margin = new Padding(0, 0, 0, 10) };
            
            Check = new CheckBox { Text = "Show Password", Dock = DockStyle.Top };
            Check.CheckedChanged += (s, e) => TXTPass.PasswordChar = Check.Checked ? '\0' : '*';

            BTN_Login = new GunaButton { Text = "LOG IN", BaseColor = System.Drawing.Color.FromArgb(17, 35, 58), ForeColor = System.Drawing.Color.White, Dock = DockStyle.Top, Height = 45, Margin = new Padding(0, 20, 0, 20), Cursor = Cursors.Hand };
            BTN_Login.Click += (s, e) => LoginUser();

            lab_Register = new Label { Text = "New here? Register Account", ForeColor = System.Drawing.Color.FromArgb(17, 35, 58), Font = new Font("Segoe UI", 10, FontStyle.Underline), Cursor = Cursors.Hand, AutoSize = true, Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter };
            lab_Register.Click += (s, e) => new frmRegistration().Show();

            statusLabel = new Label { Dock = DockStyle.Bottom, Height = 30, TextAlign = ContentAlignment.MiddleCenter, ForeColor = System.Drawing.Color.Gray, Text = "Ready" };

            rightPnl.Controls.Add(lab_Register);
            rightPnl.Controls.Add(BTN_Login);
            rightPnl.Controls.Add(Check);
            rightPnl.Controls.Add(TXTPass);
            rightPnl.Controls.Add(TXTUser);
            rightPnl.Controls.Add(new Label { Text = "Login to your account", Font = new Font("Segoe UI", 18, FontStyle.Bold), Dock = DockStyle.Top, Height = 60 });

            root.Controls.Add(rightPnl);
            root.Controls.Add(leftPnl);
            root.Controls.Add(statusLabel);
            
            this.Controls.Add(root);
        }

        private async void LoginUser()
        {
            string username = TXTUser.Text.Trim();
            string password = TXTPass.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                UIHelper.ShowWarning("Please enter credentials.", "Login");
                return;
            }

            statusLabel.Text = "Authenticating...";
            var result = await AuthService.LoginAsync(username, password);

            if (result.Success)
            {
                statusLabel.Text = "Success";
                new frmDashboard().Show();
                this.Hide();
            }
            else
            {
                statusLabel.Text = result.Message;
                UIHelper.ShowWarning(result.Message, "Login Failed");
            }
        }

        private void frmlogin_Load(object sender, EventArgs e) { }
        private void gunaPictureBox1_Click(object sender, EventArgs e) { Application.Exit(); }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void Check_CheckedChanged(object sender, EventArgs e) { }
        private void BTN_Login_Click_1(object sender, EventArgs e) { LoginUser(); }
    }
}
