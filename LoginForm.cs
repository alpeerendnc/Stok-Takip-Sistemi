using DocumentFormat.OpenXml.Office2019.Excel.RichData;
using Microsoft.Data.SqlClient;
using System;
using System.Reflection;
using System.Windows.Forms;
using StokTakip.Data;


namespace StokTakip
{
    public partial class LoginForm : Form
    {
        // Cuma günü kullandığımız readonly tanımlaması

        // Oturum bilgileri
        public static string OturumKullaniciAdi = "";
        public static string OturumRol = "";
        public static string OturumAdSoyad = "";

        public LoginForm()
        {
            InitializeComponent();
        }

        bool Login(string PrmKullaniciAdi, string PrmSifre)
        {
            //string kullaniciAdi = txt_Kadi.Text.Trim();
            //string sifre = txt_Sifre.Text.Trim();

            if (string.IsNullOrWhiteSpace(PrmKullaniciAdi) || string.IsNullOrWhiteSpace(PrmSifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifrenizi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            using (SqlConnection baglanti = new SqlConnection(Database.ConnectionString))
            {
                // dbo.Kullanicilar şemasını açıkça belirttik
                string query = "SELECT KullaniciAdi, AdSoyad, Rol FROM dbo.Kullanicilar WHERE KullaniciAdi=@kul AND Sifre=@sifre";

                using (SqlCommand komut = new SqlCommand(query, baglanti))
                {
                    komut.Parameters.AddWithValue("@kul", PrmKullaniciAdi);
                    komut.Parameters.AddWithValue("@sifre", PrmSifre);

                    try
                    {
                        baglanti.Open();
                        using (SqlDataReader dr = komut.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                OturumKullaniciAdi = dr["KullaniciAdi"].ToString();
                                OturumAdSoyad = dr["AdSoyad"].ToString();
                                OturumRol = dr["Rol"].ToString();

                                MessageBox.Show($"Hoş geldiniz, {OturumAdSoyad} ({OturumRol})", "Başarılı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                Form1 anaForm = new Form1();
                                anaForm.FormClosed += (s, args) => Application.Exit();
                                anaForm.Show();
                                this.Hide();
                                return true;
                            }
                            else
                            {
                                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return false;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }

            return true;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            Login(txt_Kadi.Text,txt_Sifre.Text);
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Login(txt_Kadi.Text,txt_Sifre.Text);
            }
        }
    }
}