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

namespace Bethel_POS
{
    public partial class dashboard : Form
    {
        //setting button border radius
        private void SetButtonRadius(Button btn, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, btn.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();
            btn.Region = new Region(path);
        }


        public dashboard()
        {
            InitializeComponent();
            //SetButtonRadius(btnCategory, 50);
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login lgn = new Login();
            lgn.ShowDialog();
        }

        private void dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void dashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            //Environment.Exit(0);
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            this.Hide();
            Customers cus = new Customers();
            cus.ShowDialog();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            this.Hide();
            Orders ord = new Orders();
            ord.ShowDialog();

        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            this.Hide();
            Category cat = new Category();
            cat.ShowDialog();
        }

        private void dashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnProducts_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Products pro = new Products();
            pro.ShowDialog();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManageUsers man = new ManageUsers();
            man.ShowDialog();
        }
    }
}
