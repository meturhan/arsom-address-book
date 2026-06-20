using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ArSoM
{
    public partial class ArSoMet : Form
    {
        public ArSoMet()
        {
            InitializeComponent();
        }

        private void YeniKayit_BT_Click(object sender, EventArgs e)
        {
            YeniKayit yeni = new YeniKayit();
            yeni.Show();
        }

        private void Guncelle_BT_Click(object sender, EventArgs e)
        {
            Guncelle gun = new Guncelle();
            gun.Show();
        }

        private void Bul_BT_Click(object sender, EventArgs e)
        {
            Bul b = new Bul();
            b.Show();
        }

    }
}