using System;
using System.Windows.Forms;

namespace RestoranOtomasyonu
{
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
        }


        private void AnaForm_Load(object sender, EventArgs e)
        {
    
        }

        private void btnMenuIslemleri_Click(object sender, EventArgs e)
        {
            Menu_Islemleri frm = new Menu_Islemleri();
            frm.Show();
        }

        private void btnMasaIslemleri_Click(object sender, EventArgs e)
        {
            Masa_Islemleri frm = new Masa_Islemleri();
            frm.Show();
        }

        private void btnSiparisRapor_Click(object sender, EventArgs e)
        {
            Siparis_Formu frm = new Siparis_Formu();
            frm.Show();
        }

        private void btnKategoriIslemleri_Click(object sender, EventArgs e)
        {
           Urun_Turleri_Islemler frm = new Urun_Turleri_Islemler();
            frm.Show();
        }
    }
}