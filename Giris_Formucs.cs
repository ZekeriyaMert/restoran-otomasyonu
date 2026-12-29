using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RestoranOtomasyonu
{
    public partial class Giris_Formu : Form
    {
        // Kendi veritabanı bağlantı cümleni buraya yazmalısın!
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=RestoranOtomasyonu;Integrated Security=True");

        public Giris_Formu()
        {
            InitializeComponent();
        }

        // Form ilk açıldığında çalışır
        private void Giris_Formu_Load(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                {
                    baglanti.Open();
                    baglanti.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı kurulamadı! Hata: " + ex.Message);
            }
        }

        // Giriş Yap butonuna tıklandığında
        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullanıcıAdı.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifreyi boş bırakmayın!");
                return;
            }

            try
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM Kullanicilar WHERE KullaniciAdi=@ad AND Sifre=@sifre";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@ad", txtKullanıcıAdı.Text);
                komut.Parameters.AddWithValue("@sifre", txtSifre.Text);

                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
                    // Giriş başarılıysa
                    MessageBox.Show("Hoş geldiniz!");
                    AnaForm anaForm = new AnaForm();
                    anaForm.Show();
                    this.Hide();
                }
                else
                {
                    // Giriş hatalıysa
                    MessageBox.Show("Kullanıcı adı veya şifre yanlış!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void Giris_Formu_Load_1(object sender, EventArgs e)
        {

        }
    }
}