using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI.WinForms;
using Guna.UI2.WinForms;
using kingdom_Preparatory_School_Management_System.Common;

namespace kingdom_Preparatory_School_Management_System
{
    public class examsviewdetails : Form
    {
        // Designer Fields
        private GunaPanel gunaPanel1;
        private GunaLabel gunaLabel1;
        private Guna2TextBox guna2TextBox4;
        private Label label4;
        private Guna2TextBox guna2TextBox3;
        private Label label3;
        private Guna2TextBox guna2TextBox2;
        private Label label2;
        private Guna2TextBox guna2TextBox1;
        private Label label1;
        private GunaPanel gunaPanel2;
        private GunaDataGridView gunaDataGridView1;
        private Guna2TextBox guna2TextBox5;
        private Label label5;
        private GunaLabel gunaLabel2;
        private GunaPanel gunaPanel3;
        private GunaLabel gunaLabel4;
        private GunaLabel gunaLabel3;
        private GunaLabel gunaLabel5;
        private DataGridViewTextBoxColumn SUBJECT;
        private DataGridViewTextBoxColumn MARKS;
        private DataGridViewTextBoxColumn POSITION;
        private DataGridViewTextBoxColumn GRADE;
        private DataGridViewTextBoxColumn REMARK;
        private GunaButton btn_view;

        public examsviewdetails()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Name = "examsviewdetails";
            this.Text = "Detailed Academic Report";
            this.Load += new System.EventHandler(this.examsviewdetails_Load);
            this.ResumeLayout(false);
        }

        private void examsviewdetails_Load(object sender, EventArgs e) { }
        private void btn_view_Click(object sender, EventArgs e) { }
        private void gunaPictureBox1_Click(object sender, EventArgs e) { Close(); }
    }
}
