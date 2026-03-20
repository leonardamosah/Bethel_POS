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
    public partial class Orders : Form
    {
        public Orders()
        {
            InitializeComponent();
        }

        private void Orders_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void Orders_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            dashboard dsh = new dashboard();
            dsh.ShowDialog();
        }

        private void Orders_Load(object sender, EventArgs e)
        {
            cmbToiletries.SelectedItem = cmbToiletries.Items[0];
        }

        private void pbDash_Click(object sender, EventArgs e)
        {
            this.Hide();
            dashboard dsh = new dashboard();
            dsh.ShowDialog();
        }

        private void btnAddNewCus_Click(object sender, EventArgs e)
        {
            
            NewCustomer newcus = new NewCustomer();
            newcus.ShowDialog();
        }

        private void btnShowAllOrders_Click(object sender, EventArgs e)
        {
            
            CustomerOrders cusord = new CustomerOrders();
            cusord.ShowDialog();
        }
    }
}
