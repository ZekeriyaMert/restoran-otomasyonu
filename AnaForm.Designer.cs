
namespace RestoranOtomasyonu
{
    partial class AnaForm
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
            this.btnRaporIslemleri = new System.Windows.Forms.Button();
            this.btnKategoriIslemleri = new System.Windows.Forms.Button();
            this.btnMenuIslemleri = new System.Windows.Forms.Button();
            this.btnMasaIslemleri = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnRaporIslemleri
            // 
            this.btnRaporIslemleri.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnRaporIslemleri.Image = global::RestoranOtomasyonu.Properties.Resources.cash_transaction_icon_194057;
            this.btnRaporIslemleri.Location = new System.Drawing.Point(328, 188);
            this.btnRaporIslemleri.Name = "btnRaporIslemleri";
            this.btnRaporIslemleri.Size = new System.Drawing.Size(176, 99);
            this.btnRaporIslemleri.TabIndex = 11;
            this.btnRaporIslemleri.Text = "Sipariş / Kasa Raporu";
            this.btnRaporIslemleri.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnRaporIslemleri.UseVisualStyleBackColor = false;
            this.btnRaporIslemleri.Click += new System.EventHandler(this.btnSiparisRapor_Click);
            // 
            // btnKategoriIslemleri
            // 
            this.btnKategoriIslemleri.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnKategoriIslemleri.Image = global::RestoranOtomasyonu.Properties.Resources.fast_food_icon_234159;
            this.btnKategoriIslemleri.Location = new System.Drawing.Point(29, 188);
            this.btnKategoriIslemleri.Name = "btnKategoriIslemleri";
            this.btnKategoriIslemleri.Size = new System.Drawing.Size(176, 99);
            this.btnKategoriIslemleri.TabIndex = 10;
            this.btnKategoriIslemleri.Text = "Ürün Türleri";
            this.btnKategoriIslemleri.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnKategoriIslemleri.UseVisualStyleBackColor = false;
            this.btnKategoriIslemleri.Click += new System.EventHandler(this.btnKategoriIslemleri_Click);
            // 
            // btnMenuIslemleri
            // 
            this.btnMenuIslemleri.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnMenuIslemleri.Image = global::RestoranOtomasyonu.Properties.Resources.restaurant_87579;
            this.btnMenuIslemleri.Location = new System.Drawing.Point(328, 55);
            this.btnMenuIslemleri.Name = "btnMenuIslemleri";
            this.btnMenuIslemleri.Size = new System.Drawing.Size(176, 99);
            this.btnMenuIslemleri.TabIndex = 9;
            this.btnMenuIslemleri.Text = "Menü İşlemleri";
            this.btnMenuIslemleri.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnMenuIslemleri.UseVisualStyleBackColor = false;
            this.btnMenuIslemleri.Click += new System.EventHandler(this.btnMenuIslemleri_Click);
            // 
            // btnMasaIslemleri
            // 
            this.btnMasaIslemleri.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnMasaIslemleri.Image = global::RestoranOtomasyonu.Properties.Resources._270108_dining_table_icon;
            this.btnMasaIslemleri.Location = new System.Drawing.Point(29, 55);
            this.btnMasaIslemleri.Name = "btnMasaIslemleri";
            this.btnMasaIslemleri.Size = new System.Drawing.Size(176, 99);
            this.btnMasaIslemleri.TabIndex = 8;
            this.btnMasaIslemleri.Text = "Masa İşlemleri";
            this.btnMasaIslemleri.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnMasaIslemleri.UseVisualStyleBackColor = false;
            this.btnMasaIslemleri.Click += new System.EventHandler(this.btnMasaIslemleri_Click);
            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::RestoranOtomasyonu.Properties.Resources.Ekran_görüntüsü_2026_06_14_224216;
            this.ClientSize = new System.Drawing.Size(554, 312);
            this.Controls.Add(this.btnRaporIslemleri);
            this.Controls.Add(this.btnKategoriIslemleri);
            this.Controls.Add(this.btnMenuIslemleri);
            this.Controls.Add(this.btnMasaIslemleri);
            this.DoubleBuffered = true;
            this.Name = "AnaForm";
            this.Text = " AnaSayfa";
            this.Load += new System.EventHandler(this.AnaForm_Load);
            this.Click += new System.EventHandler(this.btnSiparisRapor_Click);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnRaporIslemleri;
        private System.Windows.Forms.Button btnKategoriIslemleri;
        private System.Windows.Forms.Button btnMenuIslemleri;
        private System.Windows.Forms.Button btnMasaIslemleri;
    }
}

