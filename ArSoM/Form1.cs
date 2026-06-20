using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ArSoM
{
    public partial class Giris : Form
    {
        public Giris()
        {
            InitializeComponent();
        }

        private void Giris_BT_Click(object sender, EventArgs e)
        {
            string erfis = "arkadaþsorgula";
            if (textBox1.Text == erfis)
            {
                ArSoMet ars = new ArSoMet();
                ars.Show();
            }
            else
            {
                return;
            }
        }
    }
}