using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;

namespace RestoranOtomasyonu
{
    public partial class Masa_Islemleri : Form
    {

        SqlConnection baglanti = new SqlConnection(@"Data Source=.\SQLEXPRESS; Initial Catalog=RestoranOtomasyonu; Integrated Security=True");

        public Masa_Islemleri()
        {
            InitializeComponent();
        }

        private void Masa_Islemleri_Load(object sender, EventArgs e)
        {
            Listele(); 
            ButonlariGuncelle(); 
        }


        void Listele()
        {
            string sorgu = @"SELECT M.MasaNo, M.Durum, S.UrunAd, S.Adet 
                             FROM Masalar M 
                             LEFT JOIN Siparisler S ON M.MasaNo = S.MasaNo";

            SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            gridMasalar.DataSource = dt;
        }

       
        void ButonlariGuncelle()
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT MasaNo, Durum FROM Masalar", baglanti);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read())
            {
                int no = Convert.ToInt32(dr["MasaNo"]);
                string durum = dr["Durum"].ToString();

                
                Control[] btn = this.Controls.Find("btnMasa" + no, true);
                if (btn.Length > 0 && btn[0] is Button)
                {
                    btn[0].BackColor = (durum == "Dolu") ? Color.Red : Color.Green;
                }
            }
            baglanti.Close();
        }


        void DurumDegistir(int masaNo, Button btn)
        {
            baglanti.Open();
            SqlCommand komut = new SqlCommand("UPDATE Masalar SET Durum = CASE WHEN Durum='Boş' THEN 'Dolu' ELSE 'Boş' END WHERE MasaNo=@no", baglanti);
            komut.Parameters.AddWithValue("@no", masaNo);
            komut.ExecuteNonQuery();
            baglanti.Close();


            Listele();
            ButonlariGuncelle();
        }


        private void btnMasa1_Click(object sender, EventArgs e) { DurumDegistir(1, btnMasa1); }
        private void btnMasa2_Click(object sender, EventArgs e) { DurumDegistir(2, btnMasa2); }
        private void btnMasa3_Click(object sender, EventArgs e) { DurumDegistir(3, btnMasa3); }
        private void btnMasa4_Click(object sender, EventArgs e) { DurumDegistir(4, btnMasa4); }
        private void btnMasa5_Click(object sender, EventArgs e) { DurumDegistir(5, btnMasa5); }
        private void btnMasa6_Click(object sender, EventArgs e) { DurumDegistir(6, btnMasa6); }
    }
}