using System;
using System.Windows.Forms;

namespace Bethel_POS
{
    public partial class splash : Form
    {



        public splash()
        {
            InitializeComponent();
        }

        private void splash_Load(object sender, EventArgs e)
        {
            //PB.Minimum = 0;
            //PB.Maximum = 100;
            //PB.Value = 0;
            //timer1.Interval = 1000;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            PB.Value += 1;
            if (PB.Value >= PB.Maximum)
            {
                this.Hide();
                timer1.Stop();
                Login lgn = new Login();
                lgn.ShowDialog();
            
            }

        }

        private void splash_FormClosed(object sender, FormClosedEventArgs e)
        {
            //Application.Exit();
            //Environment.Exit(0);
        }

        private void splash_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
