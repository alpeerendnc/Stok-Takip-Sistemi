using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using StokTakip.Data;
using System.Drawing;

namespace StokTakip
{
    public partial class StokHareketleriForm : Form
    {
        private const string TumuText = "Tümü";

        // Grid kolon adı -> Görünecek başlık
        private static readonly (string ColumnName, string Header, bool Visible)[] KolonAyarlari =
        {
            ("HareketID",     "",         false),
            ("UrunAdi",       "Ürün",     true),
            ("HareketTipi",   "İşlem",    true),
            ("Miktar",        "Miktar",   true),
            ("HareketTarihi", "Tarih",    true),
            ("Aciklama",      "Açıklama", true),
        };

        public StokHareketleriForm()
        {
            InitializeComponent();

            dataGridView1.CellFormatting += (s, e) =>
            {
                if (dataGridView1.Columns[e.ColumnIndex].Name == "HareketTipi" && e.Value != null)
                {
                    e.CellStyle.ForeColor = e.Value.ToString() == "Giriş"
                        ? Color.FromArgb(39, 174, 96)
                        : Color.FromArgb(192, 57, 43);
                    e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                }
            };

            DataGridViewStilVer(dataGridView1);

            comboBoxHareketTipi.Items.AddRange(new object[] { TumuText, "Giriş", "Çıkış" });
            comboBoxHareketTipi.SelectedIndex = 0;

            dateTimePickerBaslangic.Value = DateTime.Today.AddMonths(-1);
            dateTimePickerBitis.Value = DateTime.Today;
            checkBoxTarihFiltrele.Checked = false;

            UrunlericomboBoxaGetir();
            StokhareketleriniGetir();
        }
        private void DataGridViewStilVer(DataGridView grid)
        {
            // Genel görünüm
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Color.White;
            grid.GridColor = Color.FromArgb(230, 230, 230);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowHeadersVisible = false; // sol taraftaki gri ok sütununu kaldırır

            // Başlık satırı
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Satırlar
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            grid.RowTemplate.Height = 32;

            // Alternatif satır rengi (zebra desen)
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);

            // Genel davranış
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }




        private void UrunlericomboBoxaGetir()
        {
            const string query = "SELECT UrunID, UrunAdi FROM Urunler ORDER BY UrunAdi";

            comboBoxUrun.Items.Clear();
            comboBoxUrun.Items.Add(new UrunSecim { UrunID = 0, UrunAdi = TumuText });

            using var baglanti = new SqlConnection(Database.ConnectionString);
            using var komut = new SqlCommand(query, baglanti);

            baglanti.Open();
            using var dr = komut.ExecuteReader();

            while (dr.Read())
            {
                comboBoxUrun.Items.Add(new UrunSecim
                {
                    UrunID = Convert.ToInt32(dr["UrunID"]),
                    UrunAdi = dr["UrunAdi"].ToString()
                });
            }

            comboBoxUrun.SelectedIndex = 0;
        }

        private void StokhareketleriniGetir()
        {
            try
            {
                DataTable tablo = HareketleriSorgula();
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = tablo;
                UygulaKolonAyarlari();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable HareketleriSorgula()
        {
            const string baseQuery = @"
                SELECT H.HareketID, U.UrunAdi, H.HareketTipi, H.Miktar,
                       H.HareketTarihi, H.Aciklama
                FROM StokHareketleri H
                INNER JOIN Urunler U ON H.UrunID = U.UrunID
                WHERE 1 = 1";

            using var baglanti = new SqlConnection(Database.ConnectionString);
            using var komut = new SqlCommand(baseQuery, baglanti);

            if (comboBoxHareketTipi.SelectedItem is string tip && tip != TumuText)
            {
                komut.CommandText += " AND H.HareketTipi = @HareketTipi";
                komut.Parameters.AddWithValue("@HareketTipi", tip);
            }

            if (comboBoxUrun.SelectedItem is UrunSecim secilenUrun && secilenUrun.UrunID != 0)
            {
                komut.CommandText += " AND H.UrunID = @UrunID";
                komut.Parameters.AddWithValue("@UrunID", secilenUrun.UrunID);
            }

            if (checkBoxTarihFiltrele.Checked)
            {
                DateTime baslangic = dateTimePickerBaslangic.Value.Date;
                DateTime bitis = dateTimePickerBitis.Value.Date.AddDays(1).AddTicks(-1);

                komut.CommandText += " AND H.HareketTarihi BETWEEN @Baslangic AND @Bitis";
                komut.Parameters.AddWithValue("@Baslangic", baslangic);
                komut.Parameters.AddWithValue("@Bitis", bitis);
            }

            komut.CommandText += " ORDER BY H.HareketTarihi DESC";

            var tablo = new DataTable();
            using var da = new SqlDataAdapter(komut);
            da.Fill(tablo);
            return tablo;
        }

        private void UygulaKolonAyarlari()
        {
            foreach (var (columnName, header, visible) in KolonAyarlari)
            {
                if (dataGridView1.Columns[columnName] is DataGridViewColumn col)
                {
                    col.Visible = visible;
                    if (visible) col.HeaderText = header;
                }
            }
        }

        private void buttonFiltrele_Click(object sender, EventArgs e)
            => StokhareketleriniGetir();

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private class UrunSecim
        {
            public int UrunID { get; set; }
            public string UrunAdi { get; set; } = "";
            public override string ToString() => UrunAdi;
        }
    }
}