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
    public partial class Guncelle : Form
    {
        public Guncelle()
        {
            InitializeComponent();
        }

        private void ARA_BT_Click(object sender, EventArgs e)
        {
            try
            {
                string kaynak = "Provider = Microsoft.Jet.OLEDB.4.0;Jet OLEDB:Database Password=\"arkadaþsorgula\";Data Source=" + System.Environment.CurrentDirectory + "\\ArSoM.mdb";
                OleDbConnection baglanti = new OleDbConnection(kaynak);
                string sorgu = "SELECT * FROM ArSoM WHERE isim LIKE '%"+ARA_TB.Text+"%'";
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand(sorgu, baglanti);
                OleDbDataAdapter adapter = new OleDbDataAdapter(komut);
                DataTable tablo = new DataTable();
                adapter.Fill(tablo);

                Bulunan_CB.Items.Clear();

                foreach (DataRow row in tablo.Rows)
                {
                    Bulunan_CB.Items.Add(row["isim"]);
                }
                baglanti.Close();

                Durum_TB.Text = "Bulunan kayýt(lar) listelendi..!";
            }
            catch
            {
                Durum_TB.Text = "Kayýt Bulunamadý..!";
            }
        }

        private void Bulunan_CB_SelectedIndexChanged(object sender, EventArgs e)
        {
            isim_TB.Text = Bulunan_CB.Text;
            bilgi_RTB.Clear();
            string kaynak = "Provider = Microsoft.Jet.OLEDB.4.0;Jet OLEDB:Database Password=\"arkadaþsorgula\";Data Source=" + System.Environment.CurrentDirectory + "\\ArSoM.mdb";
            OleDbConnection baglanti = new OleDbConnection(kaynak);
            string sorgu = "SELECT * FROM ArSoM WHERE isim = '" + Bulunan_CB.Text + "'";
            baglanti.Open();
            OleDbCommand komut = new OleDbCommand(sorgu, baglanti);
            OleDbDataAdapter adapter = new OleDbDataAdapter(komut);
            DataTable tablo = new DataTable();
            adapter.Fill(tablo);
            DataRow row = tablo.Rows[0];
            string eski = row["aciklama"].ToString();
            bilgi_RTB.Text = eski;
        }

        private void Guncelle_BT_Click(object sender, EventArgs e)
        {
            try
            {
                string kaynak = "Provider = Microsoft.Jet.OLEDB.4.0;Jet OLEDB:Database Password=\"arkadaþsorgula\";Data Source=" + System.Environment.CurrentDirectory + "\\ArSoM.mdb";
                OleDbConnection baglanti = new OleDbConnection(kaynak);
                string sorgu = "SELECT * FROM ArSoM WHERE isim = '" + Bulunan_CB.Text + "'";
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand(sorgu, baglanti);
                OleDbDataAdapter adapter = new OleDbDataAdapter(komut);
                DataTable tablo = new DataTable();
                adapter.Fill(tablo);
                DataRow row = tablo.Rows[0];
                sorgu = "UPDATE ArSoM SET aciklama='" +bilgi_RTB.Text+ "' WHERE isim ='"+isim_TB.Text+"'";
                komut.CommandText = sorgu;
                komut.ExecuteNonQuery();
                Durum_TB.Text = "Kayýt Güncellendi..!";
                baglanti.Close();
            }
            catch
            {
                Durum_TB.Text = "Kayýt Güncellenemedi..!"; 
            }
        }
    }
}