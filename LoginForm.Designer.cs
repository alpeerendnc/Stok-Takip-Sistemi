namespace StokTakip
{
    partial class LoginForm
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
            label1 = new Label();
            label2 = new Label();
            txt_Kadi = new TextBox();
            txt_Sifre = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaptionText;
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(42, 44);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 0;
            label1.Text = "Kullanıcı Adı ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaptionText;
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(42, 90);
            label2.Name = "label2";
            label2.Size = new Size(30, 15);
            label2.TabIndex = 1;
            label2.Text = "Şifre";
            // 
            // txt_Kadi
            // 
            txt_Kadi.Location = new Point(150, 44);
            txt_Kadi.Name = "txt_Kadi";
            txt_Kadi.Size = new Size(100, 23);
            txt_Kadi.TabIndex = 2;
            // 
            // txt_Sifre
            // 
            txt_Sifre.Location = new Point(150, 90);
            txt_Sifre.Name = "txt_Sifre";
            txt_Sifre.PasswordChar = '*';
            txt_Sifre.Size = new Size(100, 23);
            txt_Sifre.TabIndex = 3;
            txt_Sifre.KeyDown += textBox2_KeyDown;
            // 
            // button1
            // 
            button1.BackColor = Color.Green;
            button1.Cursor = Cursors.Hand;
            button1.Location = new Point(42, 130);
            button1.Name = "button1";
            button1.Size = new Size(140, 37);
            button1.TabIndex = 4;
            button1.Text = "Giriş Yap";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Cursor = Cursors.Hand;
            button2.Location = new Point(188, 130);
            button2.Name = "button2";
            button2.Size = new Size(140, 37);
            button2.TabIndex = 5;
            button2.Text = "Çıkış Yap";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(404, 203);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txt_Sifre);
            Controls.Add(txt_Kadi);
            Controls.Add(label2);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            Text = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_Kadi;
        private System.Windows.Forms.TextBox txt_Sifre;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}