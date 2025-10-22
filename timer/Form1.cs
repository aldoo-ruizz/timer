using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace timer
{
    
    public partial class Form1 : Form
    {
        private int segundos = 0;
        public Form1()
        {
            InitializeComponent();
            UpdateLabel();
        }

        private void btniniciar_Click(object sender, EventArgs e)
        {
            timer1.Start();
            btniniciar.Enabled = false;
            btndetener.Enabled = true;
        }

        private void btndetener_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            btniniciar.Enabled = true;
            btndetener.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            segundos++;
            UpdateLabel();
        }
        private void UpdateLabel()
        {
            lbltime.Text = string.Format("{0}s", segundos);
        }
    }
}
