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
    public class frmRegistration : Form
    {
        private Label statusLabel;
        private Guna2TextBox TXTUsers;
        private Guna2TextBox TXTPass;
        private Guna2TextBox TXTCON_Pass;
        private ComboBox Cmb_userTY;
        private GunaButton BTN_Register;

        public frmRegistration()
        {
            InitializeComponent();
            ApplyModernStyles();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Name = "frmRegistration";
            this.Text = "Registration - KPS";
            this.Load += new System.EventHandler(this.frmRegistration_Load);
            this.ResumeLayout(false);
        }

        private void ApplyModernStyles()
        {
            this.Controls.Clear();
            this.BackColor = System.Drawing.Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;

            var root = new Panel { Dock = DockStyle.Fill };
            var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(50) };
            
            TXTUsers = new Guna2TextBox { PlaceholderText = "Username", Dock = DockStyle.Top, Height = 40, Margin = new Padding(0, 0, 0, 15) };
            TXTPass = new Guna2TextBox { PlaceholderText = "Password", PasswordChar = '*', Dock = DockStyle.Top, Height = 40, Margin = new Padding(0, 0, 0, 15) };
            TXTCON_Pass = new Guna2TextBox { PlaceholderText = "Confirm Password", PasswordChar = '*', Dock = DockStyle.Top, Height = 40, Margin = new Padding(0, 0, 0, 15) };
            
            Cmb_userTY = new ComboBox { Dock = DockStyle.Top, Height = 40, DropDownStyle = ComboBoxStyle.DropDownList };
            Cmb_userTY.Items.AddRange(new[] { "Admin", "Normal User" });
            Cmb_userTY.SelectedIndex = 0;

            BTN_Register = new GunaButton { Text = "REGISTER", BaseColor = System.Drawing.Color.FromArgb(17, 35, 58), ForeColor = System.Drawing.Color.White, Dock = DockStyle.Top, Height = 45, Margin = new Padding(0, 20, 0, 10), Cursor = Cursors.Hand };
            BTN_Register.Click += (s, e) => RegisterUser();

            statusLabel = new Label { Dock = DockStyle.Bottom, Height = 30, TextAlign = ContentAlignment.MiddleCenter, ForeColor = System.Drawing.Color.Gray, Text = "Ready" };

            pnl.Controls.Add(BTN_Register);
            pnl.Controls.Add(Cmb_userTY);
            pnl.Controls.Add(new Label { Text = "User Role", Dock = DockStyle.Top, Height = 25 });
            pnl.Controls.Add(TXTCON_Pass);
            pnl.Controls.Add(TXTPass);
            pnl.Controls.Add(TXTUsers);
            pnl.Controls.Add(new Label { Text = "Create Account", Font = new Font("Segoe UI", 18, FontStyle.Bold), Dock = DockStyle.Top, Height = 60 });

            root.Controls.Add(pnl);
            root.Controls.Add(statusLabel);
            this.Controls.Add(root);
        }

        private async void RegisterUser()
        {
            string username = TXTUsers.Text.Trim();
            string password = TXTPass.Text;
            string confirm = TXTCON_Pass.Text;
            string role = Cmb_userTY.Text;

            statusLabel.Text = "Creating account...";
            var result = await AuthService.RegisterAsync(username, password, confirm, role);

            if (result.Success)
            {
                UIHelper.ShowSuccess("Registered successfully.", "Registration");
                this.Close();
            }
            else
            {
                statusLabel.Text = result.Message;
                UIHelper.ShowWarning(result.Message, "Registration Failed");
            }
        }

        private void frmRegistration_Load(object sender, EventArgs e) { }
        private void lab_Log_in_Click(object sender, EventArgs e) { this.Close(); }
        private void gunaPictureBox1_Click(object sender, EventArgs e) { this.Close(); }
        private void BTN_Register_Click_1(object sender, EventArgs e) { RegisterUser(); }
        private void Check_Pass_CheckedChanged(object sender, EventArgs e) { }
        private void Cmb_userTY_SelectedIndexChanged(object sender, EventArgs e) { }
        private void TXTCON_Pass_TextChanged(object sender, EventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
    }
}
