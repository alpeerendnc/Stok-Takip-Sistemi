namespace StokTakip
{
    partial class StokHareketleriForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            comboBoxHareketTipi = new ComboBox();
            buttonFiltrele = new Button();
            comboBoxUrun = new ComboBox();
            panel1 = new Panel();
            panel2 = new Panel();
            dateTimePickerBitis = new DateTimePicker();
            dateTimePickerBaslangic = new DateTimePicker();
            checkBoxTarihFiltrele = new CheckBox();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Bottom;
            dataGridView1.Location = new Point(0, 98);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(800, 352);
            dataGridView1.TabIndex = 0;
            // 
            // comboBoxHareketTipi
            // 
            comboBoxHareketTipi.FormattingEnabled = true;
            comboBoxHareketTipi.Location = new Point(213, 49);
            comboBoxHareketTipi.Name = "comboBoxHareketTipi";
            comboBoxHareketTipi.Size = new Size(121, 23);
            comboBoxHareketTipi.TabIndex = 1;
            // 
            // buttonFiltrele
            // 
            buttonFiltrele.Location = new Point(382, 36);
            buttonFiltrele.Name = "buttonFiltrele";
            buttonFiltrele.Size = new Size(121, 36);
            buttonFiltrele.TabIndex = 2;
            buttonFiltrele.Text = "Filtrele";
            buttonFiltrele.UseVisualStyleBackColor = true;
            buttonFiltrele.Click += buttonFiltrele_Click;
            // 
            // comboBoxUrun
            // 
            comboBoxUrun.FormattingEnabled = true;
            comboBoxUrun.Location = new Point(41, 49);
            comboBoxUrun.Name = "comboBoxUrun";
            comboBoxUrun.Size = new Size(121, 23);
            comboBoxUrun.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Controls.Add(dataGridView1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 450);
            panel1.TabIndex = 4;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.MenuHighlight;
            panel2.Controls.Add(dateTimePickerBitis);
            panel2.Controls.Add(dateTimePickerBaslangic);
            panel2.Controls.Add(checkBoxTarihFiltrele);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(comboBoxUrun);
            panel2.Controls.Add(comboBoxHareketTipi);
            panel2.Controls.Add(buttonFiltrele);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 100);
            panel2.TabIndex = 5;
            // 
            // dateTimePickerBitis
            // 
            dateTimePickerBitis.Location = new Point(588, 49);
            dateTimePickerBitis.Name = "dateTimePickerBitis";
            dateTimePickerBitis.Size = new Size(200, 23);
            dateTimePickerBitis.TabIndex = 8;
            // 
            // dateTimePickerBaslangic
            // 
            dateTimePickerBaslangic.Location = new Point(588, 12);
            dateTimePickerBaslangic.Name = "dateTimePickerBaslangic";
            dateTimePickerBaslangic.Size = new Size(200, 23);
            dateTimePickerBaslangic.TabIndex = 7;
            // 
            // checkBoxTarihFiltrele
            // 
            checkBoxTarihFiltrele.AutoSize = true;
            checkBoxTarihFiltrele.Location = new Point(486, 12);
            checkBoxTarihFiltrele.Name = "checkBoxTarihFiltrele";
            checkBoxTarihFiltrele.Size = new Size(83, 19);
            checkBoxTarihFiltrele.TabIndex = 6;
            checkBoxTarihFiltrele.Text = "checkBox1";
            checkBoxTarihFiltrele.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaptionText;
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(213, 25);
            label2.Name = "label2";
            label2.Size = new Size(35, 15);
            label2.TabIndex = 5;
            label2.Text = "İşlem";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaptionText;
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(41, 25);
            label1.Name = "label1";
            label1.Size = new Size(33, 15);
            label1.TabIndex = 4;
            label1.Text = "Ürün";
            // 
            // StokHareketleriForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "StokHareketleriForm";
            Text = "StokHareketleriForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private ComboBox comboBoxHareketTipi;
        private Button buttonFiltrele;
        private ComboBox comboBoxUrun;
        private Panel panel1;
        private Panel panel2;
        private Label label2;
        private Label label1;
        private CheckBox checkBoxTarihFiltrele;
        private DateTimePicker dateTimePickerBitis;
        private DateTimePicker dateTimePickerBaslangic;
    }
}