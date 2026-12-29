
namespace RestoranOtomasyonu
{
    partial class Siparis_Formu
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
            this.groupSiparis = new System.Windows.Forms.GroupBox();
            this.cmbMasa = new System.Windows.Forms.ComboBox();
            this.lblMasa = new System.Windows.Forms.Label();
            this.nudAdet = new System.Windows.Forms.NumericUpDown();
            this.lblÜrün = new System.Windows.Forms.Label();
            this.btnEkle = new System.Windows.Forms.Button();
            this.cmbMenu = new System.Windows.Forms.ComboBox();
            this.gridSiparisListesi = new System.Windows.Forms.DataGridView();
            this.groupHesap = new System.Windows.Forms.GroupBox();
            this.comobMasa = new System.Windows.Forms.ComboBox();
            this.btnHesapGetir = new System.Windows.Forms.Button();
            this.txtToplamTutar = new System.Windows.Forms.TextBox();
            this.rtbMesaj = new System.Windows.Forms.RichTextBox();
            this.btnSil = new System.Windows.Forms.Button();
            this.groupSiparis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSiparisListesi)).BeginInit();
            this.groupHesap.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupSiparis
            // 
            this.groupSiparis.Controls.Add(this.btnSil);
            this.groupSiparis.Controls.Add(this.cmbMasa);
            this.groupSiparis.Controls.Add(this.lblMasa);
            this.groupSiparis.Controls.Add(this.nudAdet);
            this.groupSiparis.Controls.Add(this.lblÜrün);
            this.groupSiparis.Controls.Add(this.btnEkle);
            this.groupSiparis.Controls.Add(this.cmbMenu);
            this.groupSiparis.Location = new System.Drawing.Point(12, 3);
            this.groupSiparis.Name = "groupSiparis";
            this.groupSiparis.Size = new System.Drawing.Size(487, 126);
            this.groupSiparis.TabIndex = 0;
            this.groupSiparis.TabStop = false;
            this.groupSiparis.Text = "Sipariş";
            // 
            // cmbMasa
            // 
            this.cmbMasa.FormattingEnabled = true;
            this.cmbMasa.Location = new System.Drawing.Point(76, 61);
            this.cmbMasa.Name = "cmbMasa";
            this.cmbMasa.Size = new System.Drawing.Size(121, 24);
            this.cmbMasa.TabIndex = 5;
            // 
            // lblMasa
            // 
            this.lblMasa.AutoSize = true;
            this.lblMasa.Location = new System.Drawing.Point(6, 64);
            this.lblMasa.Name = "lblMasa";
            this.lblMasa.Size = new System.Drawing.Size(46, 17);
            this.lblMasa.TabIndex = 4;
            this.lblMasa.Text = "Masa:";
            // 
            // nudAdet
            // 
            this.nudAdet.Location = new System.Drawing.Point(232, 23);
            this.nudAdet.Name = "nudAdet";
            this.nudAdet.Size = new System.Drawing.Size(54, 22);
            this.nudAdet.TabIndex = 3;
            // 
            // lblÜrün
            // 
            this.lblÜrün.AutoSize = true;
            this.lblÜrün.Location = new System.Drawing.Point(6, 30);
            this.lblÜrün.Name = "lblÜrün";
            this.lblÜrün.Size = new System.Drawing.Size(43, 17);
            this.lblÜrün.TabIndex = 2;
            this.lblÜrün.Text = "Ürün:";
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(90, 97);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(107, 23);
            this.btnEkle.TabIndex = 1;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // cmbMenu
            // 
            this.cmbMenu.FormattingEnabled = true;
            this.cmbMenu.Location = new System.Drawing.Point(76, 27);
            this.cmbMenu.Name = "cmbMenu";
            this.cmbMenu.Size = new System.Drawing.Size(121, 24);
            this.cmbMenu.TabIndex = 0;
            // 
            // gridSiparisListesi
            // 
            this.gridSiparisListesi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridSiparisListesi.Location = new System.Drawing.Point(12, 148);
            this.gridSiparisListesi.Name = "gridSiparisListesi";
            this.gridSiparisListesi.RowHeadersWidth = 51;
            this.gridSiparisListesi.RowTemplate.Height = 24;
            this.gridSiparisListesi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridSiparisListesi.Size = new System.Drawing.Size(487, 150);
            this.gridSiparisListesi.TabIndex = 2;
            // 
            // groupHesap
            // 
            this.groupHesap.Controls.Add(this.txtToplamTutar);
            this.groupHesap.Controls.Add(this.btnHesapGetir);
            this.groupHesap.Controls.Add(this.comobMasa);
            this.groupHesap.Location = new System.Drawing.Point(560, 12);
            this.groupHesap.Name = "groupHesap";
            this.groupHesap.Size = new System.Drawing.Size(235, 205);
            this.groupHesap.TabIndex = 3;
            this.groupHesap.TabStop = false;
            this.groupHesap.Text = "Hesap";
            // 
            // comobMasa
            // 
            this.comobMasa.FormattingEnabled = true;
            this.comobMasa.Location = new System.Drawing.Point(16, 42);
            this.comobMasa.Name = "comobMasa";
            this.comobMasa.Size = new System.Drawing.Size(121, 24);
            this.comobMasa.TabIndex = 0;
            // 
            // btnHesapGetir
            // 
            this.btnHesapGetir.Location = new System.Drawing.Point(29, 84);
            this.btnHesapGetir.Name = "btnHesapGetir";
            this.btnHesapGetir.Size = new System.Drawing.Size(75, 23);
            this.btnHesapGetir.TabIndex = 1;
            this.btnHesapGetir.Text = "Hesap";
            this.btnHesapGetir.UseVisualStyleBackColor = true;
            this.btnHesapGetir.Click += new System.EventHandler(this.btnHesapGetir_Click);
            // 
            // txtToplamTutar
            // 
            this.txtToplamTutar.Location = new System.Drawing.Point(16, 145);
            this.txtToplamTutar.Name = "txtToplamTutar";
            this.txtToplamTutar.Size = new System.Drawing.Size(100, 22);
            this.txtToplamTutar.TabIndex = 2;
            // 
            // rtbMesaj
            // 
            this.rtbMesaj.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbMesaj.Location = new System.Drawing.Point(560, 224);
            this.rtbMesaj.Name = "rtbMesaj";
            this.rtbMesaj.ReadOnly = true;
            this.rtbMesaj.Size = new System.Drawing.Size(235, 84);
            this.rtbMesaj.TabIndex = 4;
            this.rtbMesaj.Text = "";
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(232, 97);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(96, 23);
            this.btnSil.TabIndex = 6;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // Siparis_Formu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(811, 320);
            this.Controls.Add(this.rtbMesaj);
            this.Controls.Add(this.groupHesap);
            this.Controls.Add(this.gridSiparisListesi);
            this.Controls.Add(this.groupSiparis);
            this.Name = "Siparis_Formu";
            this.Text = "Siparis_Formu";
            this.Load += new System.EventHandler(this.Siparis_Formu_Load);
            this.groupSiparis.ResumeLayout(false);
            this.groupSiparis.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSiparisListesi)).EndInit();
            this.groupHesap.ResumeLayout(false);
            this.groupHesap.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupSiparis;
        private System.Windows.Forms.DataGridView gridSiparisListesi;
        private System.Windows.Forms.NumericUpDown nudAdet;
        private System.Windows.Forms.Label lblÜrün;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.ComboBox cmbMenu;
        private System.Windows.Forms.ComboBox cmbMasa;
        private System.Windows.Forms.Label lblMasa;
        private System.Windows.Forms.GroupBox groupHesap;
        private System.Windows.Forms.TextBox txtToplamTutar;
        private System.Windows.Forms.Button btnHesapGetir;
        private System.Windows.Forms.ComboBox comobMasa;
        private System.Windows.Forms.RichTextBox rtbMesaj;
        private System.Windows.Forms.Button btnSil;
    }
}