using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Bethel_POS
{
    public partial class Login : Form
    {

        ////image borderradius effect
        //private void pbImage_Paint(object sender, PaintEventArgs e)
        //{

        //}


        ////Placeholder
        //private void txtBox_Enter(object sender, EventArgs e)
        //{
        //    if (txtUsername.Text == "Enter username")
        //    {
        //        txtUsername.Text = "";
        //        txtUsername.ForeColor = Color.DarkSlateGray; // Change text color to black when user starts typing
        //    }
        //}

        //private void txtBox_Leave(object sender, EventArgs e)
        //{
        //    if (string.IsNullOrWhiteSpace(txtUsername.Text))
        //    {
        //        txtUsername.Text = "Enter username";
        //        txtUsername.ForeColor = Color.Gray; // Change text color to gray for placeholder text
        //    }
        //}


        public Login()
        {
            InitializeComponent();

            //txtUsername.Text = "Enter username";
            //txtUsername.ForeColor = Color.Gray;

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void pbImage_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
        }

        private void Login_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            dashboard dsh = new dashboard();
            dsh.ShowDialog();
        }

        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPass.Checked ? '\0' : '*';
        }

        private void lblcreatenewaccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            SignUp sup = new SignUp();
            sup.ShowDialog();
        }
    }
}
