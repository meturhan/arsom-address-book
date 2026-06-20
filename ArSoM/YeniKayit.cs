using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;

namespace ArSoM
{
    public partial class YeniKayit : Form
    {
        public YeniKayit()
        {
            InitializeComponent();
        }

        private void Ekle_BT_Click(object sender, EventArgs e)
        {
            try
            {
                string kaynak = "Provider = Microsoft.Jet.OLEDB.4.0;Jet OLEDB:Database Password=\"arkadaþsorgula\";Data Source=" + System.Environment.CurrentDirectory + "\\ArSoM.mdb";
                OleDbConnection baglanti = new OleDbConnection(kaynak);
                string sorgu = "INSERT INTO ArSoM (isim,aciklama) VALUES ('" + isim_TB.Text + "','" + Bilgi_RTB.Text + "')";
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand(sorgu, baglanti);
                komut.ExecuteNonQuery();
                baglanti.Close();
                Durum_TB.Text = "Ekleme Tamamlandý..!";
            }
            catch
            {
                Durum_TB.Text = "Ekleme Baþarýsýz..! (Kayýt daha önceden eklenmiþ olabilir)"; 
            }
        }
    }
}