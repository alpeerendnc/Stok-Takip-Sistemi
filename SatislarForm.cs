using Microsoft.Data.SqlClient;
using StokTakip.Data;
using StokTakip.Repositories;
using System;
using System.Windows.Forms;

namespace StokTakip
{
    public partial class SatislarForm : Form
    {
        private Form1 anaForm;

        private readonly SatisRepository satisRepository = new();

        public SatislarForm(Form1 form1)
        {
            InitializeComponent();

            anaForm = form1;

            UrunleriGetir();
        }

        void UrunleriGetir()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(satisRepository.StoktaOlanUrunleriGetir().ToArray());
        }

        public class UrunBilgi
        {
            public int UrunID { get; set; }
            public string UrunAdi { get; set; }
            public decimal Fiyat { get; set; }
            public int Stok { get; set; }

            public override string ToString()
            {
                return UrunAdi + " | Stok: " + Stok;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is UrunBilgi urun)
            {
                label4.Text = urun.Fiyat.ToString("0.00" + " ₺");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is UrunBilgi urun &&
                int.TryParse(textBox1.Text, out int adet))
            {
                decimal toplam = urun.Fiyat * adet;
                label5.Text = "Toplam" + toplam.ToString("0.00") + "₺";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is not UrunBilgi urun)
            {
                MessageBox.Show("Lütfen bir ürün seçiniz.");
                return;
            }

            if (!int.TryParse(textBox1.Text, out int adet) || adet <= 0)
            {
                MessageBox.Show("Geçerli bir adet giriniz.");
                return;
            }

            if (adet > urun.Stok)
            {
                MessageBox.Show("Yeterli stok bulunmamaktadır.");
                return;
            }

            decimal toplamTutar = urun.Fiyat * adet;

            try
            {
                satisRepository.SatisYap(urun.UrunID, adet, urun.Fiyat);

                MessageBox.Show(
                    "Satış başarıyla gerçekleştirildi.\n\n" +
                    "Ürün: " + urun.UrunAdi +
                    "\nAdet: " + adet +
                    "\nToplam: " + toplamTutar.ToString("0.00") + " ₺",
                    "Satış Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                anaForm.KritikStokYenile();

                textBox1.Clear();
                label4.Text = "0,00 ₺";
                label5.Text = "Toplam: 0,00 ₺";

                UrunleriGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Satış sırasında hata oluştu:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}