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
    public partial class Products : Form
    {
        public Products()
        {
            InitializeComponent();
        }

        private void Products_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void Products_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
        }

        private void pbDash_Click(object sender, EventArgs e)
        {
            this.Hide();
            dashboard dsh = new dashboard();
            dsh.ShowDialog();
        }

        private void btnNewProduct_Click(object sender, EventArgs e)
        {
            this.Hide();
            NewProduct newpro = new NewProduct();
            newpro.ShowDialog();
        }

        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateProducts uppro = new UpdateProducts();
            uppro.ShowDialog();

        }
    }
}
