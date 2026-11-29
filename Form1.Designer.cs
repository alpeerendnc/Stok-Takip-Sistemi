namespace StokTakip
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            comboBox1 = new ComboBox();
            label3 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            textBox3 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            dataGridView1 = new DataGridView();
            button4 = new Button();
            textBoxAra = new TextBox();
            label5 = new Label();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            button5 = new Button();
            saveFileDialog1 = new SaveFileDialog();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            button6 = new Button();
            toolTip1 = new ToolTip(components);
            label10 = new Label();
            button7 = new Button();
            button8 = new Button();
            panel1 = new Panel();
            label11 = new Label();
            listBox1 = new ListBox();
            panel3 = new Panel();
            label17 = new Label();
            label13 = new Label();
            panel4 = new Panel();
            label18 = new Label();
            label14 = new Label();
            panel2 = new Panel();
            buttonStokHareketleri = new Button();
            panel5 = new Panel();
            menuStrip1 = new MenuStrip();
            mnuStokGirisi = new ToolStripMenuItem();
            mnuSatisYap = new ToolStripMenuItem();
            mnuSatisGecmisi = new ToolStripMenuItem();
            mnuStokHareketleri = new ToolStripMenuItem();
            panel6 = new Panel();
            stokGirişiToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel2.SuspendLayout();
            panel5.SuspendLayout();
            menuStrip1.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaptionText;
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(12, 97);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 0;
            label1.Text = "Ürün Adı:";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ScrollBar;
            textBox1.Location = new Point(90, 97);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaptionText;
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(12, 135);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 2;
            label2.Text = "Kategori:";
            // 
            // comboBox1
            // 
            comboBox1.BackColor = SystemColors.ScrollBar;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(90, 135);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(100, 23);
            comboBox1.TabIndex = 3;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ActiveCaptionText;
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(15, 176);
            label3.Name = "label3";
            label3.Size = new Size(35, 15);
            label3.TabIndex = 4;
            label3.Text = "Fiyat:";
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.ScrollBar;
            textBox2.Location = new Point(90, 173);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.ActiveCaptionText;
            label4.ForeColor = SystemColors.Control;
            label4.Location = new Point(15, 214);
            label4.Name = "label4";
            label4.Size = new Size(33, 15);
            label4.TabIndex = 6;
            label4.Text = "Stok:";
            // 
            // textBox3
            // 
            textBox3.BackColor = SystemColors.ScrollBar;
            textBox3.Location = new Point(90, 214);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 7;
            // 
            // button1
            // 
            button1.BackColor = Color.LimeGreen;
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(12, 248);
            button1.Name = "button1";
            button1.Size = new Size(178, 33);
            button1.TabIndex = 8;
            button1.Text = "Ekle";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.RoyalBlue;
            button2.Location = new Point(12, 287);
            button2.Name = "button2";
            button2.Size = new Size(178, 33);
            button2.TabIndex = 9;
            button2.Text = "Güncelle ";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Red;
            button3.Location = new Point(12, 326);
            button3.Name = "button3";
            button3.Size = new Size(178, 33);
            button3.TabIndex = 10;
            button3.Text = "Sil";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.GrayText;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 24);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1227, 857);
            dataGridView1.TabIndex = 11;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellClick;
            // 
            // button4
            // 
            button4.BackColor = SystemColors.ActiveCaption;
            button4.Location = new Point(12, 365);
            button4.Name = "button4";
            button4.Size = new Size(178, 35);
            button4.TabIndex = 12;
            button4.Text = "Yazdır";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // textBoxAra
            // 
            textBoxAra.BackColor = SystemColors.ControlLightLight;
            textBoxAra.Location = new Point(29, 55);
            textBoxAra.Name = "textBoxAra";
            textBoxAra.Size = new Size(161, 23);
            textBoxAra.TabIndex = 13;
            textBoxAra.TextChanged += textBoxAra_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ActiveCaptionText;
            label5.ForeColor = SystemColors.Control;
            label5.Location = new Point(62, 37);
            label5.Name = "label5";
            label5.Size = new Size(88, 15);
            label5.TabIndex = 14;
            label5.Text = "Arama Çubuğu";
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.ActiveCaptionText;
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(16, 3);
            label6.Name = "label6";
            label6.Size = new Size(87, 15);
            label6.TabIndex = 15;
            label6.Text = "Toplam Ürün: 0";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.ActiveCaptionText;
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(16, 27);
            label7.Name = "label7";
            label7.Size = new Size(84, 15);
            label7.TabIndex = 16;
            label7.Text = "Toplam Stok: 0";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = SystemColors.ActiveCaptionText;
            label8.ForeColor = SystemColors.ButtonFace;
            label8.Location = new Point(16, 55);
            label8.Name = "label8";
            label8.Size = new Size(87, 15);
            label8.TabIndex = 17;
            label8.Text = "En Pahalı Ürün:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = SystemColors.ActiveCaptionText;
            label9.ForeColor = SystemColors.ButtonFace;
            label9.Location = new Point(16, 82);
            label9.Name = "label9";
            label9.Size = new Size(105, 15);
            label9.TabIndex = 18;
            label9.Text = "Ortalama Fiyat: 0 ₺";
            // 
            // button5
            // 
            button5.BackColor = Color.Green;
            button5.Location = new Point(12, 406);
            button5.Name = "button5";
            button5.Size = new Size(178, 33);
            button5.TabIndex = 19;
            button5.Text = "Excel `e Aktar";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // chart1
            // 
            chart1.BackColor = Color.DarkGray;
            chartArea2.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chart1.Legends.Add(legend2);
            chart1.Location = new Point(3, 272);
            chart1.Name = "chart1";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chart1.Series.Add(series2);
            chart1.Size = new Size(446, 587);
            chart1.TabIndex = 20;
            chart1.Text = "chart1";
            // 
            // button6
            // 
            button6.Location = new Point(12, 445);
            button6.Name = "button6";
            button6.Size = new Size(178, 35);
            button6.TabIndex = 21;
            button6.Text = "Temizle";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(15, 13);
            label10.Name = "label10";
            label10.Size = new Size(44, 15);
            label10.TabIndex = 22;
            label10.Text = "label10";
            // 
            // button7
            // 
            button7.BackColor = SystemColors.MenuHighlight;
            button7.Location = new Point(15, 573);
            button7.Name = "button7";
            button7.Size = new Size(175, 39);
            button7.TabIndex = 23;
            button7.Text = "Satış Yap";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.SlateBlue;
            button8.Location = new Point(15, 618);
            button8.Name = "button8";
            button8.Size = new Size(175, 39);
            button8.TabIndex = 24;
            button8.Text = "Satış Geçmişi";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // panel1
            // 
            panel1.AutoSize = true;
            panel1.Controls.Add(label11);
            panel1.Cursor = Cursors.Hand;
            panel1.Location = new Point(289, 214);
            panel1.Name = "panel1";
            panel1.Size = new Size(102, 48);
            panel1.TabIndex = 25;
            panel1.Click += panel1_Click;
            panel1.Paint += panel1_Paint;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = SystemColors.ActiveCaptionText;
            label11.ForeColor = SystemColors.ButtonFace;
            label11.Location = new Point(15, 17);
            label11.Name = "label11";
            label11.Size = new Size(72, 15);
            label11.TabIndex = 0;
            label11.Text = "Kritik Stok: 0";
            // 
            // listBox1
            // 
            listBox1.BackColor = SystemColors.GrayText;
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(250, 87);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(162, 109);
            listBox1.TabIndex = 26;
            listBox1.Visible = false;
            // 
            // panel3
            // 
            panel3.AutoSize = true;
            panel3.Cursor = Cursors.Hand;
            panel3.Location = new Point(13, 159);
            panel3.Name = "panel3";
            panel3.Size = new Size(95, 53);
            panel3.TabIndex = 28;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.BackColor = SystemColors.ActiveCaptionText;
            label17.ForeColor = SystemColors.ButtonFace;
            label17.Location = new Point(80, 35);
            label17.Name = "label17";
            label17.Size = new Size(13, 15);
            label17.TabIndex = 1;
            label17.Text = "0";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = SystemColors.ActiveCaptionText;
            label13.ForeColor = SystemColors.ButtonFace;
            label13.Location = new Point(3, 35);
            label13.Name = "label13";
            label13.Size = new Size(73, 15);
            label13.TabIndex = 0;
            label13.Text = "Toplam Satış";
            // 
            // panel4
            // 
            panel4.AutoSize = true;
            panel4.Controls.Add(label17);
            panel4.Controls.Add(label18);
            panel4.Controls.Add(label13);
            panel4.Controls.Add(label14);
            panel4.Cursor = Cursors.Hand;
            panel4.Location = new Point(13, 100);
            panel4.Name = "panel4";
            panel4.Size = new Size(96, 53);
            panel4.TabIndex = 29;
            panel4.Paint += panel4_Paint;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = SystemColors.ActiveCaptionText;
            label18.ForeColor = SystemColors.ButtonFace;
            label18.Location = new Point(80, 5);
            label18.Name = "label18";
            label18.Size = new Size(13, 15);
            label18.TabIndex = 1;
            label18.Text = "0";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = SystemColors.ActiveCaptionText;
            label14.ForeColor = SystemColors.ButtonFace;
            label14.Location = new Point(3, 5);
            label14.Name = "label14";
            label14.Size = new Size(71, 15);
            label14.TabIndex = 0;
            label14.Text = "Toplam Ciro";
            // 
            // panel2
            // 
            panel2.Controls.Add(buttonStokHareketleri);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(comboBox1);
            panel2.Controls.Add(button8);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(button7);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(button6);
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(textBoxAra);
            panel2.Controls.Add(label5);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(222, 881);
            panel2.TabIndex = 30;
            // 
            // buttonStokHareketleri
            // 
            buttonStokHareketleri.Location = new Point(15, 663);
            buttonStokHareketleri.Name = "buttonStokHareketleri";
            buttonStokHareketleri.Size = new Size(175, 37);
            buttonStokHareketleri.TabIndex = 25;
            buttonStokHareketleri.Text = "Stok Hareketleri";
            buttonStokHareketleri.UseVisualStyleBackColor = true;
            buttonStokHareketleri.Click += buttonStokHareketleri_Click;
            // 
            // panel5
            // 
            panel5.Controls.Add(dataGridView1);
            panel5.Controls.Add(menuStrip1);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(222, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(1227, 881);
            panel5.TabIndex = 31;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuStokGirisi });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1227, 24);
            menuStrip1.TabIndex = 12;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuStokGirisi
            // 
            mnuStokGirisi.DropDownItems.AddRange(new ToolStripItem[] { mnuSatisYap, mnuSatisGecmisi, mnuStokHareketleri, stokGirişiToolStripMenuItem });
            mnuStokGirisi.Name = "mnuStokGirisi";
            mnuStokGirisi.Size = new Size(90, 20);
            mnuStokGirisi.Text = "Satış İşlemleri";
            // 
            // mnuSatisYap
            // 
            mnuSatisYap.Name = "mnuSatisYap";
            mnuSatisYap.Size = new Size(180, 22);
            mnuSatisYap.Text = "Satış Yap";
            mnuSatisYap.Click += mnuSatisYap_Click;
            // 
            // mnuSatisGecmisi
            // 
            mnuSatisGecmisi.Name = "mnuSatisGecmisi";
            mnuSatisGecmisi.Size = new Size(180, 22);
            mnuSatisGecmisi.Text = "Satış Geçmişi";
            mnuSatisGecmisi.Click += mnuSatisGecmisi_Click;
            // 
            // mnuStokHareketleri
            // 
            mnuStokHareketleri.Name = "mnuStokHareketleri";
            mnuStokHareketleri.Size = new Size(180, 22);
            mnuStokHareketleri.Text = "Stok Hareketleri";
            mnuStokHareketleri.Click += mnuStokHareketleri_Click;
            // 
            // panel6
            // 
            panel6.Controls.Add(chart1);
            panel6.Controls.Add(label6);
            panel6.Controls.Add(label7);
            panel6.Controls.Add(panel4);
            panel6.Controls.Add(label8);
            panel6.Controls.Add(panel3);
            panel6.Controls.Add(label9);
            panel6.Controls.Add(listBox1);
            panel6.Controls.Add(panel1);
            panel6.Dock = DockStyle.Right;
            panel6.Location = new Point(1025, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(424, 881);
            panel6.TabIndex = 32;
            // 
            // stokGirişiToolStripMenuItem
            // 
            stokGirişiToolStripMenuItem.Name = "stokGirişiToolStripMenuItem";
            stokGirişiToolStripMenuItem.Size = new Size(180, 22);
            stokGirişiToolStripMenuItem.Text = "Stok Girişi";
            stokGirişiToolStripMenuItem.Click += stokGirişiToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SteelBlue;
            ClientSize = new Size(1449, 881);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(panel2);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private ComboBox comboBox1;
        private Label label3;
        private TextBox textBox2;
        private Label label4;
        private TextBox textBox3;
        private Button button1;
        private Button button2;
        private Button button3;
        private DataGridView dataGridView1;
        private Button button4;
        private TextBox textBoxAra;
        private Label label5;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Button button5;
        private SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private Button button6;
        private ToolTip toolTip1;
        private Label label10;
        private Button button7;
        private Button button8;
        private Panel panel1;
        private Label label11;
        private ListBox listBox1;
        private Panel panel3;
        private Label label17;
        private Label label13;
        private Panel panel4;
        private Label label18;
        private Label label14;
        private Panel panel2;
        private Panel panel5;
        private Panel panel6;
        private Button buttonStokHareketleri;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuStokGirisi;
        private ToolStripMenuItem mnuSatisYap;
        private ToolStripMenuItem mnuSatisGecmisi;
        private ToolStripMenuItem mnuStokHareketleri;
        private ToolStripMenuItem stokGirişiToolStripMenuItem;
    }
}
