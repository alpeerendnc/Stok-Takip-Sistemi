using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using DocumentFormat.OpenXml.Packaging;
using ClosedXML.Excel;
using System.Windows.Forms.DataVisualization.Charting;
using StokTakip.Data;

namespace StokTakip
{
    public partial class SatisGecmisiForm : Form
    {
        private readonly string connectionString =
    @"Server=26SRRWRK090\SQLEXPRESS;Database=StokTakipDB;Trusted_Connection=True;TrustServerCertificate=True;";
        public SatisGecmisiForm()
        {
            InitializeComponent();

            DataGridViewStilVer(dataGridView1);

            SatislariGetir();

            GrafiğiGetir();

         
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



        void SatislariGetir()
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                baglanti.Open();

                // Satış geçmişi
                string query = @"
            SELECT 
                S.SatisID,
                U.UrunAdi,
                S.Adet,
                S.BirimFiyat,
                S.ToplamTutar,
                S.SatisTarihi
            FROM Satislar S
            INNER JOIN Urunler U
                ON S.UrunID = U.UrunID
            ORDER BY S.SatisTarihi DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, baglanti);

                DataTable tablo = new DataTable();
                da.Fill(tablo);

                dataGridView1.DataSource = tablo;

                // Sütun başlıkları
                dataGridView1.Columns["SatisID"].HeaderText = "Satış No";
                dataGridView1.Columns["UrunAdi"].HeaderText = "Ürün";
                dataGridView1.Columns["Adet"].HeaderText = "Adet";
                dataGridView1.Columns["BirimFiyat"].HeaderText = "Birim Fiyat";
                dataGridView1.Columns["ToplamTutar"].HeaderText = "Toplam Tutar";
                dataGridView1.Columns["SatisTarihi"].HeaderText = "Satış Tarihi";

                dataGridView1.Columns["BirimFiyat"].DefaultCellStyle.Format = "N2";
                dataGridView1.Columns["ToplamTutar"].DefaultCellStyle.Format = "N2";
                dataGridView1.Columns["SatisTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";

                dataGridView1.Columns["ToplamTutar"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dataGridView1.Columns["Adet"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["BirimFiyat"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                dataGridView1.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;


                // İSTATİSTİKLER
                string istatistikQuery = @"
            SELECT
                COUNT(*) AS ToplamSatis,
                ISNULL(SUM(Adet), 0) AS ToplamAdet,
                ISNULL(SUM(ToplamTutar), 0) AS ToplamCiro
            FROM Satislar";

                using (SqlCommand komut =
                    new SqlCommand(istatistikQuery, baglanti))
                {
                    using (SqlDataReader dr = komut.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            label2.Text =
                                "Toplam Satış: " +
                                dr["ToplamSatis"].ToString();

                            label3.Text =
                                "Toplam Adet: " +
                                dr["ToplamAdet"].ToString();

                            label4.Text =
                                "Toplam Ciro: " +
                                Convert.ToDecimal(dr["ToplamCiro"])
                                .ToString("N2") + " ₺";
                        }
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SatislariGetir();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            DateTime baslangic = dateTimePicker1.Value.Date;
            DateTime bitis = dateTimePicker2.Value.Date.AddDays(1);

            using (SqlConnection baglanti = new SqlConnection(Database.ConnectionString))
            {
                baglanti.Open();

                string query = @"
                    SELECT 
                        S.SatisID,
                        U.UrunAdi,
                        S.Adet,
                        S.BirimFiyat,
                        S.ToplamTutar,
                        S.SatisTarihi
                    FROM Satislar S 
                    INNER JOIN Urunler U
                        ON S.UrunID = U.UrunID
                    WHERE S.SatisTarihi >= @baslangic
                     AND S.SatisTarihi < @bitis
                    ORDER BY S.SatisTarihi DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, baglanti);

                da.SelectCommand.Parameters.AddWithValue("@baslangic", baslangic);
                da.SelectCommand.Parameters.AddWithValue("@bitis", bitis);

                DataTable tablo = new DataTable();
                da.Fill(tablo);

                dataGridView1.DataSource = tablo;

                string istatistikQuery = @"
                    SELECT
                        COUNT(*) AS ToplamSatis,
                        ISNULL(SUM(Adet),0) AS ToplamAdet,
                        ISNULL(SUM(ToplamTutar),0) AS ToplamCiro
                    FROM dbo.Satislar
                    WHERE SatisTarihi >= @baslangic
                     AND SatisTarihi < @bitis";

                using (SqlCommand komut =
                     new SqlCommand(istatistikQuery, baglanti))
                {
                    komut.Parameters.AddWithValue("@baslangic", baslangic);
                    komut.Parameters.AddWithValue("@bitis", bitis);


                    using (SqlDataReader dr = komut.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            label2.Text =
                                "Toplam Satış:" +
                                dr["ToplamSatis"].ToString();
                            label3.Text =
                                "Toplam Adet:" +
                                dr["ToplamAdet"].ToString();
                            label4.Text =
                                "Toplam Ciro" +
                                Convert.ToDecimal(dr["ToplamCiro"])
                                .ToString("N2") + "₺";


                        }
                    }
                    
                }





            }
            GrafiğiGetir(baslangic, bitis);




        }

        private void button3_Click(object sender, EventArgs e)
        {
            DateTime baslangic = dateTimePicker1.Value.Date;
            DateTime bitis = dateTimePicker2.Value.Date.AddDays(1);

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT  
                        S.SatisID,
                        U.UrunAdi,
                        S.Adet,
                        S.BirimFiyat,
                        S.ToplamTutar,
                        S.SatisTarihi   
                    FROM dbo.Satislar S
                    INNER JOIN dbo.Urunler U
                        ON S.UrunID = U.UrunID
                    WHERE  S.SatisTarihi >= @baslangic
                     AND S.SatisTarihi <@bitis
                    ORDER BY S.SatisTarihi DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, baglanti);

                da.SelectCommand.Parameters.AddWithValue("@baslangic", baslangic);
                da.SelectCommand.Parameters.AddWithValue("@bitis", bitis);

                DataTable tablo = new DataTable();
                da.Fill(tablo);

                if (tablo.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Seçilen tarih aralığında satış bulunamadı",
                        "Bilgi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();

                saveFileDialog.Filter = "Excel Dosyası (*.xlsx)|*.xlsx";

                saveFileDialog.FileName =
                    "Satis Geçmişi.xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Satış Geçmişi");

                        ws.Cell(1, 1).InsertTable(tablo);
                        ws.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                    }
                    MessageBox.Show(
                        "Satış geçmişi Excel'e başarılı bir şekilde aktarıldı",
                        "Başarılı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                        );
                }
                      
                     


            }
        }
        void GrafiğiGetir(DateTime? baslangic = null, DateTime? bitis = null)
        {
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                baglanti.Open();

                string query = @"
                    SELECT
                        U.UrunAdi,
                        SUM(S.Adet) AS ToplamAdet
                    FROM dbo.Satislar S
                        INNER JOIN dbo.Urunler U
                            ON S.UrunID = U.UrunID 
                    WHERE 1 = 1";

                if (baslangic.HasValue && bitis.HasValue)
                {
                    query += @"
                        AND S.SatisTarihi >= @baslangic
                        AND S.SatisTarihi < @bitis";
                }
                query += @"
                    GROUP BY U.UrunAdi
                    ORDER BY ToplamAdet DESC";

                using (SqlCommand komut = new SqlCommand(query,baglanti))
                {
                    if (baslangic.HasValue && bitis.HasValue)
                    {
                        komut.Parameters.AddWithValue(
                            "@baslangic",
                            baslangic.Value);

                        komut.Parameters.AddWithValue(
                            "@bitis",
                            bitis.Value);
                    }
                    using (SqlDataReader dr = komut.ExecuteReader())
                    {
                        chart1.Series.Clear();
                        chart1.Titles.Clear();

                        chart1.Titles.Add("Ürünlere Göre Satılan Adet");

                        Series seri = new Series("Satılan Adet");

                        seri.ChartType = SeriesChartType.Column;
                        seri.IsValueShownAsLabel = true;

                        string enCokSatanUrun = "";
                        int enCokSatanAdet = 0;



                        while (dr.Read())
                        {
                            string urunAdi = dr["UrunAdi"].ToString();
                            int adet = Convert.ToInt32(dr["ToplamAdet"]);

                            seri.Points.AddXY(urunAdi, adet);

                            if (adet > enCokSatanAdet)
                            {
                                enCokSatanAdet = adet;
                                enCokSatanUrun = urunAdi;
                            }



                        }
                        if (enCokSatanAdet > 0)
                        {
                            label5.Text =
                                "En Çok Satan Ürün: " +
                                enCokSatanUrun +
                                "(" + enCokSatanAdet + "adet)";
                        }

                        else
                        {
                            label5.Text = "En Çok Satan Ürün";
                        }


                        chart1.Series.Add(seri);

                        chart1.ChartAreas[0].AxisX.Title = "Ürün";
                        chart1.ChartAreas[0].AxisY.Title = "Satılan Adet";
                    }
                }

            }
        }
    }
}
