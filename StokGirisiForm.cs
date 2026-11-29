using StokTakip.Repositories;
using System;
using System.Linq;
using System.Windows.Forms;


namespace StokTakip
{
    public partial class StokGirisiForm : Form
    {
        private Form1 anaForm;
        private readonly StokRepository stokRepository = new();

        public StokGirisiForm(Form1 form1)
        {
            InitializeComponent();
            anaForm = form1;
            UrunleriGetir();
        }

        void UrunleriGetir()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(stokRepository.TumUrunleriGetir().ToArray());
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is SatislarForm.UrunBilgi urun)
            {
                label1.Text = "Mevcut Stok: " + urun.Stok;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is not SatislarForm.UrunBilgi urun)
            {
                MessageBox.Show("Lütfen bir ürün seçiniz.");
                return;
            }

            if (!int.TryParse(textBox1.Text, out int adet) || adet <= 0)
            {
                MessageBox.Show("Geçerli bir adet giriniz.");
                return;
            }

            try
            {
                stokRepository.StokGirisiYap(urun.UrunID, adet, textBox2.Text);

                MessageBox.Show(
                    "Stok girişi başarıyla gerçekleştirildi.\n\n" +
                    "Ürün: " + urun.UrunAdi +
                    "\nEklenen Adet: " + adet,
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                anaForm.KritikStokYenile();

                textBox1.Clear();
                textBox2.Clear();
                UrunleriGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Stok girişi sırasında hata oluştu:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is SatislarForm.UrunBilgi urun)
            {
                label1.Text = "Mevcut Stok " + urun.Stok;
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is not SatislarForm.UrunBilgi urun)
            {
                MessageBox.Show("Lütfen bir ürün seçiniz.");
                return;
            }

            if (int.TryParse(textBox1.Text, out int adet) || adet < 0)
            {
                MessageBox.Show("Geçerli bir adet giriniz.");
                return;
            }

            try
            {
                stokRepository.StokGirisiYap(urun.UrunID, adet, textBox2.Text);

                MessageBox.Show(
                    "Stok girişi başarıyla gerçekleştirildi.\n\n" +
                    "Ürün: " + urun.UrunAdi +
                    "\nEklenen Adet: " + adet,
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);


                anaForm.KritikStokYenile();

                textBox1.Clear();
                textBox2.Clear();
                UrunleriGetir();

            }

            catch (Exception ex)
            {
                MessageBox.Show(
                    "Stok girişi sırasında hata oluştu:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }





        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }
    }
}