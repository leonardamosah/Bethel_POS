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
    public partial class NewProduct : Form
    {
        public NewProduct()
        {
            InitializeComponent();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void btnAddNewCategory_Click(object sender, EventArgs e)
        {
            
            CreateNewCategory newcat = new CreateNewCategory();
            newcat.ShowDialog();
        }

        private void NewProduct_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void NewProduct_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
        }

        private void pbDash_Click(object sender, EventArgs e)
        {
            this.Hide();
            Products pro = new Products();
            pro.ShowDialog();
        }
    }
}
