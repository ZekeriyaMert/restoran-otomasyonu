using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RestoranOtomasyonu
{
    public partial class Urun_Turleri_Islemler : Form
    {
       
        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS; Initial Catalog=RestoranOtomasyonu; Integrated Security=True");
        int secilenID = 0;

        public Urun_Turleri_Islemler() { InitializeComponent(); }

        private void Urun_Turleri_Islemler_Load(object sender, EventArgs e)
        {
            Listele(); 
        }

        void Listele()
        {
            try
            {
                
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM UrunTurleri", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gridTurler.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("INSERT INTO UrunTurleri (TurAd) VALUES (@ad)", baglanti);
                komut.Parameters.AddWithValue("@ad", txtKatagoriAdı.Text);
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Başarıyla eklendi!");
                Listele(); 
                txtKatagoriAdı.Clear(); 
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); baglanti.Close(); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenID != 0)
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("DELETE FROM UrunTurleri WHERE TurID = @id", baglanti);
                komut.Parameters.AddWithValue("@id", secilenID);
                komut.ExecuteNonQuery();
                baglanti.Close();
                Listele();
                txtKatagoriAdı.Clear();
            }
        }

        private void btnGüncelle_Click(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("UPDATE UrunTurleri SET TurAd = @yeniAd WHERE TurID = @id", baglanti);
                komut.Parameters.AddWithValue("@yeniAd", txtKatagoriAdı.Text);
                komut.Parameters.AddWithValue("@id", secilenID);
                komut.ExecuteNonQuery();
                baglanti.Close();
                Listele();
                MessageBox.Show("Kategori güncellendi!");
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); baglanti.Close(); }
        }

        private void gridTurler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
       
            if (gridTurler.CurrentRow != null)
            {
                secilenID = Convert.ToInt32(gridTurler.CurrentRow.Cells[0].Value);
                txtKatagoriAdı.Text = gridTurler.CurrentRow.Cells[1].Value.ToString();
            }
        }

        private void Urun_Turleri_Islemler_Load_1(object sender, EventArgs e)
        {
            Listele();
        }
    }
}