using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Data;
using ClosedXML.Excel;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;



namespace StokTakip
{
    public partial class Form1 : Form


    {

        SqlConnection baglanti = new SqlConnection(
    "Server=26SRRWRK090\\SQLEXPRESS;Database=StokTakipDB;Trusted_Connection=True;TrustServerCertificate=True;");
        int secilenID = 0;


        public Form1()
        {
            InitializeComponent();

            label10.Text = "Kullanıcı: " + LoginForm.OturumAdSoyad + "" +
                            "Rol: " + LoginForm.OturumRol;

            //Personelin yapamayacağı işlemler

            if (LoginForm.OturumRol == "Personel")
            {
                button1.Enabled = false;
                button2.Enabled = false;
                button3.Enabled = false;

                toolTip1.SetToolTip(button1, "Bu işlem için admin yetkisi gereklidir");
                toolTip1.SetToolTip(button2, "Bu işlem için admin yetkisi gereklidir");
                toolTip1.SetToolTip(button3, "Bu işlem için admin yetkisi gereklidir");
            }

            else if (LoginForm.OturumRol == "Admin")
            {
                button1.Enabled = true;
                button2.Enabled = true;
                button3.Enabled = true;
            }

            UrunleriGetir();

            KategorileriGetir();

            GrafikleriGuncelle();

            IstatistikleriGetir();

            KritikStokKontrol();

            listBox1.Visible = false;



        }
        void KritikStokKontrol()
        {
            using (SqlConnection baglanti = new SqlConnection(
         @"Server=26SRRWRK090\SQLEXPRESS;Database=StokTakipDB;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                baglanti.Open();

                // 1. Kritik Stok Sayısını Getir
                string queryCount = "SELECT COUNT(*) FROM Urunler WHERE Stok <= 5";
                using (SqlCommand komut = new SqlCommand(queryCount, baglanti))
                {
                    int kritikStokSayisi = Convert.ToInt32(komut.ExecuteScalar());

                    if (kritikStokSayisi > 0)
                    {
                        label11.Text = "⚠ Kritik Stok: " + kritikStokSayisi + " ürün";
                        panel1.Visible = true;
                    }
                    else
                    {
                        label11.Text = "✓ Kritik stok bulunmuyor";
                        panel1.Visible = true;
                    }
                }

                // 2. Kritik Stoktaki Ürünleri ListBox'a Ekle
                listBox1.Items.Clear(); // Önceki kalan verileri temizle

                string queryList = "SELECT UrunAdi, Stok FROM Urunler WHERE Stok <= 5";
                using (SqlCommand komutList = new SqlCommand(queryList, baglanti))
                {
                    using (SqlDataReader dr = komutList.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // ListBox'a formatlı olarak ekler: "Laptop - Stok: 3"
                            listBox1.Items.Add(dr["UrunAdi"].ToString() + " - Stok: " + dr["Stok"].ToString());
                        }
                    }
                }

                if (listBox1.Items.Count == 0)
                {
                    listBox1.Items.Add("Kritik seviyede ürün yok.");
                }
            }
        }


        public void KritikStokYenile()
        {
            KritikStokKontrol();
        }
        void UrunleriGetir()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT
                U.UrunID,
                U.UrunAdi,
                K.KategoriAdi,
                U.Fiyat,
                U.Stok
              FROM Urunler U
              INNER JOIN Kategoriler K
              ON U.KategoriID = K.KategoriID",
                    baglanti);

                DataTable tablo = new DataTable();
                da.Fill(tablo);

                dataGridView1.DataSource = tablo;

                dataGridView1.Columns["UrunID"].Visible = false;
                dataGridView1.Columns["UrunAdi"].HeaderText = "Ürün Adı";
                dataGridView1.Columns["KategoriAdi"].HeaderText = "Kategori";
                dataGridView1.Columns["Fiyat"].HeaderText = "Fiyat (₺)";
                dataGridView1.Columns["Stok"].HeaderText = "Stok Adedi";

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.ReadOnly = true;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;

                // --- YENİ EKLENEN MODERN GÖRÜNÜM AYARLARI ---
                dataGridView1.BorderStyle = BorderStyle.None;
                dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dataGridView1.BackgroundColor = Color.White;

                dataGridView1.RowTemplate.Height = 32;
                dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
                dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 153, 255);
                dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

                dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);

                dataGridView1.EnableHeadersVisualStyles = false;
                dataGridView1.ColumnHeadersHeight = 35;
                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 62, 80);
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

                // Kritik stok renklendirmesi
                foreach (DataGridViewRow satir in dataGridView1.Rows)
                {
                    if (satir.Cells["Stok"].Value != null)
                    {
                        int stok = Convert.ToInt32(satir.Cells["Stok"].Value);
                        if (stok <= 5)
                        {
                            satir.DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 230); // Yumuşak Kırmızı
                            satir.DefaultCellStyle.ForeColor = Color.DarkRed;
                        }
                    }
                }
            }
            finally
            {
                baglanti.Close();
            }

            GrafikleriGuncelle();
            IstatistikleriGetir();
        }




        void KategorileriGetir()
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand("SELECT * FROM Kategoriler", baglanti);

            SqlDataReader okuyucu = komut.ExecuteReader();

            while (okuyucu.Read())
            {
                comboBox1.Items.Add(
                    new KeyValuePair<int, string>(
                        Convert.ToInt32(okuyucu["KategoriID"]),
                        okuyucu["KategoriAdi"].ToString()
                    )
                );
            }

            okuyucu.Close();
            baglanti.Close();
        }
        void IstatistikleriGetir()
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand(@"
        SELECT
            COUNT(*) AS ToplamUrun,
            SUM(Stok) AS ToplamStok,
            AVG(Fiyat) AS OrtalamaFiyat
        FROM Urunler", baglanti);

            SqlDataReader dr = komut.ExecuteReader();

            if (dr.Read())
            {

                label6.Text = "Toplam Ürün: " + dr["ToplamUrun"].ToString();
                label7.Text = "Toplam Stok: " + dr["ToplamStok"].ToString();
                label9.Text = "Ortalama Fiyat: " +
                    Convert.ToDecimal(dr["OrtalamaFiyat"]).ToString("0.00") + " ₺";


            }


            dr.Close();

            baglanti.Close();

            baglanti.Open();

            SqlCommand satiskomut = new SqlCommand(@"
               SELECT 
                    COUNT(*) AS ToplamSatis,
                    ISNULL (SUM(ToplamTutar), 0) AS ToplamCiro
               FROM Satislar", baglanti);

            SqlDataReader satisDR = satiskomut.ExecuteReader();

            if (satisDR.Read())
            {
                label17.Text =
                    satisDR["ToplamSatis"].ToString();
                label18.Text =
                    Convert.ToDecimal(satisDR["ToplamCiro"])
                    .ToString("N2") + " ₺";
            }

            satisDR.Close();
            baglanti.Close();




            baglanti.Open();

            SqlCommand komut2 = new SqlCommand(
                "SELECT TOP 1 UrunAdi FROM Urunler ORDER BY Fiyat DESC",
                baglanti);

            object enPahali = komut2.ExecuteScalar();

            label8.Text =
                "En Pahalı Ürün: " +
                enPahali?.ToString();

            baglanti.Close();
        }
        private void GrafikleriGuncelle()
        {
            try
            {
                // 1. Grafik alanını ve serileri temizle
                chart1.Series.Clear();
                chart1.ChartAreas[0].Position.Auto = true;
                chart1.ChartAreas[0].InnerPlotPosition.Auto = true;

                // 2. Yeni seri oluştur
                Series seri = new Series("Kategori Stokları");
                seri.ChartType = SeriesChartType.Column;
                seri.IsValueShownAsLabel = true;

                // 3. Sütun İndekslerine Göre Gruplama (1 = Kategori, 3 = Stok Adedi)
                var kategoriStoklari = dataGridView1.Rows
                    .Cast<DataGridViewRow>()
                    .Where(row => !row.IsNewRow && row.Cells[1].Value != null && row.Cells[3].Value != null)
                    .GroupBy(row => row.Cells[1].Value.ToString())
                    .Select(g => new
                    {
                        Kategori = g.Key,
                        ToplamStok = g.Sum(r => Convert.ToInt32(r.Cells[3].Value))
                    });

                // 4. Verileri grafiğe ekle
                foreach (var item in kategoriStoklari)
                {
                    seri.Points.AddXY(item.Kategori, item.ToplamStok);
                }

                chart1.Series.Add(seri);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Grafik Güncelleme Hatası: " + ex.Message);
            }
        }







        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. Grafik alanının pozisyonunu ve boyutunu koda devret
            chart1.ChartAreas[0].Position.Auto = true;

            // 2. Grafik alanının dış boşluklarını sıfırla (Bütün kutuya yayılması için)
            chart1.ChartAreas[0].InnerPlotPosition.Auto = true;

            // 3. Yazıların ve eksenlerin birbirine girmemesi için otomatik aralık sağla
            chart1.ChartAreas[0].AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;

            // 4. Veritabanındaki gerçek verilerle grafiği oluştur
            GrafikleriGuncelle();
        }

        private void button1_Click(object sender, EventArgs e)

        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
                return;
            }

            if (!decimal.TryParse(textBox2.Text, out decimal fiyat))
            {
                MessageBox.Show("Geçerli bir fiyat giriniz.");
                return;
            }

            if (!int.TryParse(textBox3.Text, out int stok))
            {
                MessageBox.Show("Geçerli bir stok miktarı giriniz.");
                return;
            }

            baglanti.Open();
            SqlCommand komut = new SqlCommand(
                "INSERT INTO Urunler (UrunAdi,KategoriID,Fiyat,Stok) VALUES (@ad,@kategori,@fiyat,@stok)", baglanti

                );

            komut.Parameters.AddWithValue("@ad", textBox1.Text);
            komut.Parameters.AddWithValue("@kategori",
    ((KeyValuePair<int, string>)comboBox1.SelectedItem).Key);
            komut.Parameters.AddWithValue("@fiyat", fiyat);
            komut.Parameters.AddWithValue("@stok", stok); ;

            komut.ExecuteNonQuery();

            baglanti.Close();

            MessageBox.Show("Ürüm Eklendi");
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.SelectedIndex = -1;
            textBox1.Focus();

            UrunleriGetir();




        }



        private void button2_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand eskiStokKomut = new SqlCommand(
                "SELECT Stok From Urunler WHERE UrunID=@id",
                baglanti);
            eskiStokKomut.Parameters.AddWithValue("@id", secilenID);

            int eskiStok = Convert.ToInt32(
                eskiStokKomut.ExecuteScalar());

            string urunAdi = textBox1.Text;
            decimal fiyat = Convert.ToDecimal(textBox2.Text);
            int yeniStok = Convert.ToInt32(textBox3.Text);


            int stokFarki = yeniStok - eskiStok;



            SqlCommand komut = new SqlCommand(
                "UPDATE Urunler SET UrunAdi=@ad, fiyat=@fiyat, stok=@stok WHERE UrunID= @id",
                baglanti);

            komut.Parameters.AddWithValue("@ad", textBox1.Text);
            komut.Parameters.AddWithValue("@fiyat", Convert.ToDecimal(textBox2.Text));
            komut.Parameters.AddWithValue("@stok", Convert.ToInt32(textBox3.Text));
            komut.Parameters.AddWithValue("@id", secilenID);

            int sonuc = komut.ExecuteNonQuery();

            if (stokFarki != 0)
            {
                string hareketTipi;
                string aciklama;
                int miktar;

                if (stokFarki > 0)
                {
                    hareketTipi = "Giriş";
                    aciklama = "Stok Girişi";
                    miktar = stokFarki;

                }

                else
                {
                    hareketTipi = "Çıkış";
                    aciklama = "Stok Azaltma";
                    miktar = Math.Abs(stokFarki);
                }

                SqlCommand hareketKomut = new SqlCommand(@"
                    INSERT INTO stokTakipHareketleri 
                        (UrunID,HareketTipi,Miktar,Aciklama)
                    Value
                        (@UrunID,@HareketTipi,@Miktar,@Aciklama)",
                    baglanti);

                hareketKomut.Parameters.AddWithValue(
                    "@UrunID", secilenID);
                hareketKomut.Parameters.AddWithValue(
                    "@HareketTipi", hareketTipi);
                hareketKomut.Parameters.AddWithValue(
                    "@Miktar", miktar);
                hareketKomut.Parameters.AddWithValue(
                    "@Aciklama", aciklama);

                hareketKomut.ExecuteNonQuery();
            }
            baglanti.Close();

            MessageBox.Show(
        "Ürün başarıyla güncellendi.\n\n" +
        "Eski stok: " + eskiStok +
        "\nYeni stok: " + yeniStok,
        "Bilgi",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);

            UrunleriGetir();


        }

        private void button3_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "DELETE FROM Urunler WHERE UrunID=@id",
                baglanti);

            komut.Parameters.AddWithValue("@id", secilenID);

            komut.ExecuteNonQuery();

            baglanti.Close();

            MessageBox.Show("Ürün silindi");

            UrunleriGetir();
        }

        private void textBoxAra_TextChanged(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT
            U.UrunID,
            U.UrunAdi,
            K.KategoriAdi,
            U.Fiyat,
            U.Stok
          FROM Urunler U
          INNER JOIN Kategoriler K
          ON U.KategoriID = K.KategoriID
          WHERE U.UrunAdi LIKE @ara", baglanti);

            da.SelectCommand.Parameters.AddWithValue("@ara", "%" + textBoxAra.Text + "%");

            DataTable tablo = new DataTable();

            da.Fill(tablo);

            dataGridView1.DataSource = tablo;

            baglanti.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)

        {


            if (comboBox1.SelectedIndex == -1)
                return;
            {
                baglanti.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT 
                      U.UrunID,
                      U.UrunAdi,
                      K.KategoriAdi,          
                      U.Fiyat,                      
                      U.Stok   
                    From Urunler U 
                    INNER JOIN Kategoriler K
                    ON U.KategoriID = K.KategoriID
                    WHERE K.KategoriID = @id ", baglanti);
                da.SelectCommand.Parameters.AddWithValue(
                    "@id",
                    ((KeyValuePair<int, string>)comboBox1.SelectedItem).Key);

                DataTable tablo = new DataTable();

                da.Fill(tablo);

                dataGridView1.DataSource = tablo;

                dataGridView1.Columns["UrunID"].Visible = false;

                dataGridView1.Columns["UrunAdi"].HeaderText = "Ürün Adı";
                dataGridView1.Columns["KategoriAdi"].HeaderText = "Kategori";
                dataGridView1.Columns["Fiyat"].HeaderText = "Fiyat (₺)";
                dataGridView1.Columns["Stok"].HeaderText = "Stok Adedi";

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.ReadOnly = true;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;


                baglanti.Close();


            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font baslikFont = new Font("Arial", 16, FontStyle.Bold);
            Font font = new Font("Arial", 10);

            int x = 50;
            int y = 50;
            int kolonGenisligi = 150;
            int satirYuksekligi = 25;

            // Başlık
            e.Graphics.DrawString("STOK TAKİP RAPORU",
                baslikFont,
                Brushes.Black,
                x,
                y);

            y += 40;

            // Kolon başlıkları
            foreach (DataGridViewColumn kolon in dataGridView1.Columns)
            {
                if (kolon.Visible)
                {
                    e.Graphics.DrawString(
                        kolon.HeaderText,
                        font,
                        Brushes.Black,
                        x,
                        y);

                    x += kolonGenisligi;
                }
            }

            y += satirYuksekligi;

            // Satırlar
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow)
                    continue;

                x = 50;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (dataGridView1.Columns[cell.ColumnIndex].Visible)
                    {
                        e.Graphics.DrawString(
                            cell.Value?.ToString() ?? "",
                            font,
                            Brushes.Black,
                            x,
                            y);

                        x += kolonGenisligi;
                    }
                }

                y += satirYuksekligi;

                // Sayfa dolarsa dur
                if (y > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = false;
                    break;
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Excel Dosyası (*.xlsx)|*.xlsx";
            saveFileDialog1.FileName = "Stok Raporu.xlsx";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("Stoklar");

                    // 1. BAŞLIKLARI YAZDIRMA
                    int excelSutun = 1;
                    foreach (DataGridViewColumn col in dataGridView1.Columns)
                    {
                        if (col.Visible)
                        {
                            ws.Cell(1, excelSutun).Value = col.HeaderText;
                            ws.Cell(1, excelSutun).Style.Font.Bold = true; // Başlığı koyu yap
                            excelSutun++;
                        }
                    }

                    // 2. VERİLERİ YAZDIRMA
                    int excelSatir = 2;
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            excelSutun = 1; // Her satır başında sütun sayacını sıfırla

                            foreach (DataGridViewColumn col in dataGridView1.Columns)
                            {
                                if (col.Visible)
                                {
                                    var hucreDegeri = row.Cells[col.Index].Value;

                                    if (hucreDegeri != null && hucreDegeri != DBNull.Value)
                                    {
                                        // Veri tipine göre doğru dönüştürme yapalım
                                        if (col.Name == "Fiyat" && decimal.TryParse(hucreDegeri.ToString(), out decimal fiyat))
                                        {
                                            ws.Cell(excelSatir, excelSutun).Value = fiyat;
                                            ws.Cell(excelSatir, excelSutun).Style.NumberFormat.Format = "#,##0.00 ₺";
                                        }
                                        else if (col.Name == "Stok" && int.TryParse(hucreDegeri.ToString(), out int stok))
                                        {
                                            ws.Cell(excelSatir, excelSutun).Value = stok;
                                        }
                                        else
                                        {
                                            ws.Cell(excelSatir, excelSutun).Value = hucreDegeri.ToString();
                                        }
                                    }
                                    else
                                    {
                                        ws.Cell(excelSatir, excelSutun).Value = "";
                                    }

                                    excelSutun++;
                                }
                            }
                            excelSatir++;
                        }
                    }

                    ws.Columns().AdjustToContents(); // Sütun genişliklerini otomatik ayarla
                    wb.SaveAs(saveFileDialog1.FileName);

                    MessageBox.Show("Excel dosyası başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Seçilen ID'yi hafızaya al
                secilenID = Convert.ToInt32(row.Cells["UrunID"].Value);

                // TextBox'ları doldur
                textBox1.Text = row.Cells["UrunAdi"].Value?.ToString();
                textBox2.Text = row.Cells["Fiyat"].Value?.ToString();
                textBox3.Text = row.Cells["Stok"].Value?.ToString();

                // ComboBox'ta ilgili kategoriyi otomatik seç
                string secilenKategoriAdi = row.Cells["KategoriAdi"].Value?.ToString();

                if (!string.IsNullOrEmpty(secilenKategoriAdi))
                {
                    for (int i = 0; i < comboBox1.Items.Count; i++)
                    {
                        var item = (KeyValuePair<int, string>)comboBox1.Items[i];
                        if (item.Value == secilenKategoriAdi)
                        {
                            comboBox1.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
        }

        void FormuTemizle()
        {
            secilenID = 0;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.SelectedIndex = -1;
            dataGridView1.ClearSelection();
            textBox1.Focus();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            SatislarForm satislarForm = new SatislarForm(this);
            satislarForm.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            SatisGecmisiForm form = new SatisGecmisiForm();
            form.ShowDialog();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Click(object sender, EventArgs e)
        {
            listBox1.Visible = !listBox1.Visible;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonStokHareketleri_Click(object sender, EventArgs e)
        {
            StokHareketleriForm form = new StokHareketleriForm();
            form.ShowDialog();
        }

        private void mnuSatisYap_Click(object sender, EventArgs e)
        {
            SatislarForm f = new SatislarForm(this);
            f.ShowDialog();
        }

        private void mnuSatisGecmisi_Click(object sender, EventArgs e)
        {
            SatisGecmisiForm f = new SatisGecmisiForm();
            f.ShowDialog();
        }

        private void mnuStokHareketleri_Click(object sender, EventArgs e)
        {
            StokHareketleriForm f = new StokHareketleriForm();
            f.ShowDialog();
        }

        private void stokGirişiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StokGirisiForm f = new StokGirisiForm(this);
            f.ShowDialog();
        }
    }

}


