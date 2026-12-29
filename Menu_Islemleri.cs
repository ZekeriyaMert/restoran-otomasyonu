using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RestoranOtomasyonu
{
    public partial class Menu_Islemleri : Form
    {
       
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=RestoranOtomasyonu;Integrated Security=True");

        public Menu_Islemleri()
        {
            InitializeComponent();
        }

        private void Menu_Islemleri_Load(object sender, EventArgs e)
        {
            Listele();
            KategoriGetir();
        }

        void KategoriGetir()
        {
            baglanti.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM UrunTurleri", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbKategori.DataSource = dt;
            cmbKategori.DisplayMember = "TurAd"; 
            cmbKategori.ValueMember = "TurID";   
            baglanti.Close();
        }
        public void Listele()
        {
            baglanti.Open();
          
            string sorgu = @"SELECT M.UrunID, M.UrunAd, M.Fiyat, T.TurAd 
                     FROM Menuler M 
                     JOIN UrunTurleri T ON M.TurID = T.TurID";

            SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gridMenu.DataSource = dt; 
            baglanti.Close();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
           
                if (string.IsNullOrEmpty(txtYemekAdi.Text) || string.IsNullOrEmpty(txtFiyat.Text))
                {
                    MessageBox.Show("Lütfen yemek adını ve fiyatı girin!");
                    return;
                }

                baglanti.Open();

         
                SqlCommand komut = new SqlCommand("INSERT INTO Menuler (UrunAd, Fiyat, TurID) VALUES (@ad, @fiyat, @turid)", baglanti);

                komut.Parameters.AddWithValue("@ad", txtYemekAdi.Text);

           
                komut.Parameters.AddWithValue("@fiyat", decimal.Parse(txtFiyat.Text.Replace(".", ",")));

     
                komut.Parameters.AddWithValue("@turid", Convert.ToInt32(cmbKategori.SelectedValue));

                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Ürün başarıyla eklendi!");

             
                Listele();

           
                txtYemekAdi.Clear();
                txtFiyat.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

      

        private void btnGüncelle_Click(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State != ConnectionState.Open) baglanti.Open();

               
                SqlCommand komut = new SqlCommand("UPDATE Menuler SET UrunAd = @ad, Fiyat = @fiyat WHERE UrunID = @id", baglanti);

                komut.Parameters.AddWithValue("@ad", txtYemekAdi.Text); 
                komut.Parameters.AddWithValue("@fiyat", decimal.Parse(txtFiyat.Text.Replace('.', ',')));
                komut.Parameters.AddWithValue("@id", gridMenu.CurrentRow.Cells["UrunID"].Value); 

                komut.ExecuteNonQuery();
                baglanti.Close();

                Listele(); 
                MessageBox.Show("Ürün başarıyla güncellendi!");
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); baglanti.Close(); }
        }

        

        private void gridMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        
            txtYemekAdi.Text = gridMenu.CurrentRow.Cells["UrunAd"].Value.ToString();
            txtFiyat.Text = gridMenu.CurrentRow.Cells["Fiyat"].Value.ToString();
        }
        private void txtYemekAra_TextChanged(object sender, EventArgs e)
        {
           
            MenuArama(txtYemekAra.Text);
        }

        public void MenuArama(string aranacakKelime)
        {
            try
            {
                if (baglanti.State != ConnectionState.Open) baglanti.Open();

      
                string komut = "SELECT UrunID, UrunAd, Fiyat FROM Menuler WHERE UrunAd LIKE @aranan";

                SqlDataAdapter da = new SqlDataAdapter(komut, baglanti);
             
                da.SelectCommand.Parameters.AddWithValue("@aranan", "%" + aranacakKelime + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                gridMenu.DataSource = dt; 
                baglanti.Close();
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); baglanti.Close(); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State != ConnectionState.Open) baglanti.Open();

                SqlCommand komut = new SqlCommand("DELETE FROM Menuler WHERE UrunID = @id", baglanti);
                komut.Parameters.AddWithValue("@id", gridMenu.CurrentRow.Cells["UrunID"].Value);

                komut.ExecuteNonQuery();
                baglanti.Close();

                Listele();
                MessageBox.Show("Silindi.");
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); baglanti.Close(); }
        }
    }
}