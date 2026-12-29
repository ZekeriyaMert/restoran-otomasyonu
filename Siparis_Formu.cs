using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RestoranOtomasyonu
{
    public partial class Siparis_Formu : Form
    {
        
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS; Initial Catalog=RestoranOtomasyonu; Integrated Security=True");

        public Siparis_Formu() { InitializeComponent(); }

        
        private void Siparis_Formu_Load(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();

                // Her iki kutuyu da temizle
                cmbMasa.Items.Clear();
             comobMasa.Items.Clear();

                // Veritabanından masaları çek
                SqlCommand komut = new SqlCommand("SELECT MasaNo FROM Masalar", baglanti);
                SqlDataReader dr = komut.ExecuteReader();

                while (dr.Read())
                {
                    string masaNo = dr["MasaNo"].ToString();
                    cmbMasa.Items.Add(masaNo);        // Sipariş kısmındaki
                    comobMasa.Items.Add(masaNo);  // Hesap kısmındaki
                }
                dr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
            ListeleSiparisler();
            ComboBoxDoldur();
        }

       
        void ListeleSiparisler()
        {
            try
            {
                baglanti.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Siparisler", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gridSiparisListesi.DataSource = dt; 
                baglanti.Close();
            }
            catch { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

   
        void ComboBoxDoldur()
        {
            try
            {
                baglanti.Open();

                
                SqlDataAdapter daUrun = new SqlDataAdapter("SELECT UrunAd FROM Menuler", baglanti);
                DataTable dtUrun = new DataTable();
                daUrun.Fill(dtUrun);
                cmbMenu.DataSource = dtUrun;
              cmbMenu.DisplayMember = "UrunAd";

              
                SqlDataAdapter daMasa = new SqlDataAdapter("SELECT MasaNo FROM Masalar", baglanti);
                DataTable dtMasa = new DataTable();
                daMasa.Fill(dtMasa);

                cmbMasa.DataSource = dtMasa.Copy();
                cmbMasa.DisplayMember = "MasaNo";

            

                baglanti.Close();
            }
            catch { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

     
        private void btnEkle_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Seçilen ürün: " + cmbMenu.Text);
            try
            {
                baglanti.Open();

                
                SqlCommand cmdFiyat = new SqlCommand("SELECT Fiyat FROM Menuler WHERE UrunAd = @urun", baglanti);
                cmdFiyat.Parameters.AddWithValue("@urun", cmbMenu.Text);

                object sonuc = cmdFiyat.ExecuteScalar();

                if (sonuc != null) 
                {
                    decimal birimFiyat = Convert.ToDecimal(sonuc);
                    decimal toplamFiyat = birimFiyat * nudAdet.Value;

                  
                    SqlCommand komut = new SqlCommand("INSERT INTO Siparisler (MasaNo, UrunAd, Adet, ToplamFiyat) VALUES (@masa, @urun, @adet, @toplam)", baglanti);
                    komut.Parameters.AddWithValue("@masa", cmbMasa.Text);
                    komut.Parameters.AddWithValue("@urun",cmbMenu.Text);
                    komut.Parameters.AddWithValue("@adet", nudAdet.Value);
                    komut.Parameters.AddWithValue("@toplam", toplamFiyat); 

                    komut.ExecuteNonQuery();
                    MessageBox.Show("Sipariş başarıyla eklendi.");
                }
                else
                {
                    MessageBox.Show("Ürün fiyatı bulunamadı!");
                }

                baglanti.Close();

               
                ListeleSiparisler();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }

        }

        private void btnHesapGetir_Click(object sender, EventArgs e)
        {



            // 1. Masa seçimi kontrolü
            if (comobMasa.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen hesap almak için bir masa seçin!");
                return;
            }

            try
            {
                baglanti.Open();

                // 2. O masadaki tüm siparişlerin fiyatlarını topla
                // ISNULL(..., 0) sayesinde masada sipariş yoksa 0 döner
                string sorgu = "SELECT ISNULL(SUM(ToplamFiyat), 0) FROM Siparisler WHERE MasaNo = @masa";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@masa", comobMasa.Text);

                object sonuc = komut.ExecuteScalar();
                baglanti.Close();

                // 3. Sonucu hem kutuya hem de altına yazdık
                if (sonuc != null)
                {
                    txtToplamTutar.Text = sonuc.ToString() + " TL";

                    // Senin o mesajı yazdırdığın yer (rtbMesaj'a mesajı veriyoruz)
                    rtbMesaj.Text = "Masa " + comobMasa.Text + " için toplam tutar: " + sonuc.ToString() + " TL.\n\n" +
                                    "Hesabınız başarıyla alınmıştır.\n" +
                                    "Bizi tercih ettiğiniz için teşekkür ederiz, tekrar bekleriz!";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }

            ListeleSiparisler();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
        
            if (gridSiparisListesi.SelectedRows.Count > 0)
            {
          
                int id = Convert.ToInt32(gridSiparisListesi.SelectedRows[0].Cells["SiparisID"].Value);

                baglanti.Open();
                SqlCommand komut = new SqlCommand("DELETE FROM Siparisler WHERE SiparisID = @id", baglanti);
                komut.Parameters.AddWithValue("@id", id);
                komut.ExecuteNonQuery();
                baglanti.Close();

             ListeleSiparisler();

                MessageBox.Show("Sipariş listeden silindi.");
            }
            else
            {
                MessageBox.Show("Lütfen silmek için listeden bir sipariş seçin!");
            }
        }
    }
}