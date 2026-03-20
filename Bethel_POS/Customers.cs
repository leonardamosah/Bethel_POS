using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bethel_POS
{
    public partial class Customers : Form
    {
        public Customers()
        {
            InitializeComponent();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Customers_Load(object sender, EventArgs e)
        {

        }

        private void Customers_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void Customers_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            dashboard dsh = new dashboard();
            dsh.ShowDialog();
        }

        private void pbDash_Click(object sender, EventArgs e)
        {
            this.Hide();
            dashboard dsh = new dashboard();
            dsh.ShowDialog();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            NewCustomer newcus = new NewCustomer();
            newcus.ShowDialog();
        }
    }
}
