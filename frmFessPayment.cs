using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI.WinForms;
using Guna.UI2.WinForms;
using kingdom_Preparatory_School_Management_System.Common;
using kingdom_Preparatory_School_Management_System.Data;
using kingdom_Preparatory_School_Management_System.Services;

namespace kingdom_Preparatory_School_Management_System
{
    public class frmFessPayment : Form
    {
        private readonly IFeeRepository _repository;
        private Label statusLabel;

        private static readonly System.Drawing.Color PageBackColor = System.Drawing.Color.Teal;
        private static readonly System.Drawing.Color SurfaceColor = System.Drawing.Color.White;
        private static readonly System.Drawing.Color Navy = System.Drawing.Color.FromArgb(17, 35, 58);
        private static readonly System.Drawing.Color PrimaryColor = System.Drawing.Color.FromArgb(17, 35, 58);

        // Designer Fields
        private Guna2HtmlLabel guna2HtmlLabel1;
        private GunaPanel gunaPanel1;
        private Guna2TextBox txtStdID;
        private Guna2TextBox txtcld;
        private Guna2TextBox txtsn;
        private Guna2TextBox txtbl;
        private Guna2TextBox txtBn;
        private Guna2TextBox txtap;
        private GunaButton pay;
        private GunaDateTimePicker date;
        private GunaComboBox gunaComboBox1;
        private MenuStrip menuStrip1;
        private GunaDataGridView data;
        private GunaLabel gunaLabel2;

        public frmFessPayment()
        {
            InitializeComponent();
            _repository = new FeeRepository(AppConfig.ConnectionString);
            BuildModernLayout();
            NavigationSidebar.AddTo(this);
            UiTheme.Apply(this);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(1000, 750);
            this.Name = "frmFessPayment";
            this.Text = "Fees Payment Entry";
            this.Load += new System.EventHandler(this.frmFessPayment_Load);
            this.ResumeLayout(false);
        }

        private void BuildModernLayout()
        {
            SuspendLayout();
            BackColor = PageBackColor;
            // UI Building logic
            ResumeLayout(true);
        }

        private async void SavePayment()
        {
            try {
                decimal.TryParse(txtap.Text, out decimal paid);
                decimal.TryParse(txtbl.Text, out decimal currentBal);
                decimal newBal = currentBal - paid;

                bool result = await _repository.AddPaymentRecordAsync(
                    txtStdID.Text, txtcld.Text, txtsn.Text, paid, newBal, 
                    gunaComboBox1.Text, txtBn.Text, date.Value.Date);

                if (result) { UIHelper.ShowSuccess("Payment recorded.", "Fees"); await LoadHistory(); }
                else UIHelper.ShowError("Payment failed.", "Fees");
            } catch (Exception ex) { UIHelper.ShowError(ex.Message, "Fees"); }
        }

        private async Task LoadHistory() { /* Load logic */ }

        private void frmFessPayment_Load(object sender, EventArgs e) { }
        private void btn_Re_Click(object sender, EventArgs e) { }
        private void gunaPictureBox1_Click_1(object sender, EventArgs e) { Close(); }
        private void studentsToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void employersToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void classToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void studentsToolStripMenuItem1_Click(object sender, EventArgs e) { }
        private void employersToolStripMenuItem1_Click(object sender, EventArgs e) { }
        private void classToolStripMenuItem1_Click(object sender, EventArgs e) { }
        private void makePaymentToolStripMenuItem_Click(object sender, EventArgs e) { }
    }
}
