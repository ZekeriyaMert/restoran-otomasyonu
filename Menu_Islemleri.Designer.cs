
namespace RestoranOtomasyonu
{
    partial class Menu_Islemleri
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
            this.grpBoxİşlemler = new System.Windows.Forms.GroupBox();
            this.gridMenu = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtYemekAra = new System.Windows.Forms.TextBox();
            this.lblYemekAra = new System.Windows.Forms.Label();
            this.grpMenüKayıtİşlemleri = new System.Windows.Forms.GroupBox();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.txtFiyat = new System.Windows.Forms.TextBox();
            this.lblfiyat = new System.Windows.Forms.Label();
            this.txtYemekAdi = new System.Windows.Forms.TextBox();
            this.lblYemekAdı = new System.Windows.Forms.Label();
            this.btnGüncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.grpBoxİşlemler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMenu)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.grpMenüKayıtİşlemleri.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBoxİşlemler
            // 
            this.grpBoxİşlemler.Controls.Add(this.btnGüncelle);
            this.grpBoxİşlemler.Controls.Add(this.btnSil);
            this.grpBoxİşlemler.Controls.Add(this.btnKaydet);
            this.grpBoxİşlemler.Location = new System.Drawing.Point(229, 134);
            this.grpBoxİşlemler.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxİşlemler.Name = "grpBoxİşlemler";
            this.grpBoxİşlemler.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxİşlemler.Size = new System.Drawing.Size(390, 77);
            this.grpBoxİşlemler.TabIndex = 15;
            this.grpBoxİşlemler.TabStop = false;
            this.grpBoxİşlemler.Text = "İşlemler";
            // 
            // gridMenu
            // 
            this.gridMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMenu.Location = new System.Drawing.Point(26, 231);
            this.gridMenu.Name = "gridMenu";
            this.gridMenu.RowHeadersWidth = 51;
            this.gridMenu.RowTemplate.Height = 24;
            this.gridMenu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridMenu.Size = new System.Drawing.Size(593, 171);
            this.gridMenu.TabIndex = 14;
            this.gridMenu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridMenu_CellClick);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtYemekAra);
            this.groupBox2.Controls.Add(this.lblYemekAra);
            this.groupBox2.Location = new System.Drawing.Point(26, 134);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(197, 77);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Menüde Ara";
            // 
            // txtYemekAra
            // 
            this.txtYemekAra.Location = new System.Drawing.Point(91, 27);
            this.txtYemekAra.Name = "txtYemekAra";
            this.txtYemekAra.Size = new System.Drawing.Size(100, 22);
            this.txtYemekAra.TabIndex = 1;
            this.txtYemekAra.TextChanged += new System.EventHandler(this.txtYemekAra_TextChanged);
            // 
            // lblYemekAra
            // 
            this.lblYemekAra.AutoSize = true;
            this.lblYemekAra.Location = new System.Drawing.Point(7, 32);
            this.lblYemekAra.Name = "lblYemekAra";
            this.lblYemekAra.Size = new System.Drawing.Size(81, 17);
            this.lblYemekAra.TabIndex = 0;
            this.lblYemekAra.Text = "Yemek Ara:";
            // 
            // grpMenüKayıtİşlemleri
            // 
            this.grpMenüKayıtİşlemleri.Controls.Add(this.cmbKategori);
            this.grpMenüKayıtİşlemleri.Controls.Add(this.txtFiyat);
            this.grpMenüKayıtİşlemleri.Controls.Add(this.lblfiyat);
            this.grpMenüKayıtİşlemleri.Controls.Add(this.txtYemekAdi);
            this.grpMenüKayıtİşlemleri.Controls.Add(this.lblYemekAdı);
            this.grpMenüKayıtİşlemleri.Location = new System.Drawing.Point(27, 22);
            this.grpMenüKayıtİşlemleri.Name = "grpMenüKayıtİşlemleri";
            this.grpMenüKayıtİşlemleri.Size = new System.Drawing.Size(592, 100);
            this.grpMenüKayıtİşlemleri.TabIndex = 12;
            this.grpMenüKayıtİşlemleri.TabStop = false;
            this.grpMenüKayıtİşlemleri.Text = "Menü Kayıt İşlemleri";
            // 
            // cmbKategori
            // 
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(233, 41);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(121, 24);
            this.cmbKategori.TabIndex = 7;
            // 
            // txtFiyat
            // 
            this.txtFiyat.Location = new System.Drawing.Point(448, 41);
            this.txtFiyat.Name = "txtFiyat";
            this.txtFiyat.Size = new System.Drawing.Size(100, 22);
            this.txtFiyat.TabIndex = 6;
            // 
            // lblfiyat
            // 
            this.lblfiyat.AutoSize = true;
            this.lblfiyat.Location = new System.Drawing.Point(388, 41);
            this.lblfiyat.Name = "lblfiyat";
            this.lblfiyat.Size = new System.Drawing.Size(42, 17);
            this.lblfiyat.TabIndex = 5;
            this.lblfiyat.Text = "Fiyat:";
            // 
            // txtYemekAdi
            // 
            this.txtYemekAdi.Location = new System.Drawing.Point(96, 41);
            this.txtYemekAdi.Name = "txtYemekAdi";
            this.txtYemekAdi.Size = new System.Drawing.Size(100, 22);
            this.txtYemekAdi.TabIndex = 1;
            // 
            // lblYemekAdı
            // 
            this.lblYemekAdı.AutoSize = true;
            this.lblYemekAdı.Location = new System.Drawing.Point(10, 41);
            this.lblYemekAdı.Name = "lblYemekAdı";
            this.lblYemekAdı.Size = new System.Drawing.Size(79, 17);
            this.lblYemekAdı.TabIndex = 0;
            this.lblYemekAdı.Text = "Yemek Adı:";
            // 
            // btnGüncelle
            // 
            this.btnGüncelle.Image = global::RestoranOtomasyonu.Properties.Resources.repeat_update_refresh_reload_sync_icon_225556;
            this.btnGüncelle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGüncelle.Location = new System.Drawing.Point(257, 19);
            this.btnGüncelle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGüncelle.Name = "btnGüncelle";
            this.btnGüncelle.Size = new System.Drawing.Size(127, 49);
            this.btnGüncelle.TabIndex = 2;
            this.btnGüncelle.Text = "Güncelle";
            this.btnGüncelle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGüncelle.UseVisualStyleBackColor = true;
            this.btnGüncelle.Click += new System.EventHandler(this.btnGüncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Image = global::RestoranOtomasyonu.Properties.Resources.vcsconflicting_93497;
            this.btnSil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSil.Location = new System.Drawing.Point(133, 19);
            this.btnSil.Margin = new System.Windows.Forms.Padding(4);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(117, 49);
            this.btnSil.TabIndex = 3;
            this.btnSil.Text = "Sil";
            this.btnSil.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.Image = global::RestoranOtomasyonu.Properties.Resources.Save_Icon_icon_icons_com_69139;
            this.btnKaydet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKaydet.Location = new System.Drawing.Point(6, 19);
            this.btnKaydet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(120, 49);
            this.btnKaydet.TabIndex = 0;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // Menu_Islemleri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 425);
            this.Controls.Add(this.grpBoxİşlemler);
            this.Controls.Add(this.gridMenu);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.grpMenüKayıtİşlemleri);
            this.Name = "Menu_Islemleri";
            this.Text = "Menu_Islemleri";
            this.Load += new System.EventHandler(this.Menu_Islemleri_Load);
            this.grpBoxİşlemler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMenu)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.grpMenüKayıtİşlemleri.ResumeLayout(false);
            this.grpMenüKayıtİşlemleri.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBoxİşlemler;
        private System.Windows.Forms.Button btnGüncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.DataGridView gridMenu;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtYemekAra;
        private System.Windows.Forms.Label lblYemekAra;
        private System.Windows.Forms.GroupBox grpMenüKayıtİşlemleri;
        private System.Windows.Forms.TextBox txtFiyat;
        private System.Windows.Forms.Label lblfiyat;
        private System.Windows.Forms.TextBox txtYemekAdi;
        private System.Windows.Forms.Label lblYemekAdı;
        private System.Windows.Forms.ComboBox cmbKategori;
    }
}