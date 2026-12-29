
namespace RestoranOtomasyonu
{
    partial class Urun_Turleri_Islemler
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
            this.btnGüncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.groupÜrünBilgileri = new System.Windows.Forms.GroupBox();
            this.txtKatagoriAdı = new System.Windows.Forms.TextBox();
            this.lblKatagoriAdı = new System.Windows.Forms.Label();
            this.gridTurler = new System.Windows.Forms.DataGridView();
            this.grpBoxİşlemler.SuspendLayout();
            this.groupÜrünBilgileri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTurler)).BeginInit();
            this.SuspendLayout();
            // 
            // grpBoxİşlemler
            // 
            this.grpBoxİşlemler.Controls.Add(this.btnGüncelle);
            this.grpBoxİşlemler.Controls.Add(this.btnSil);
            this.grpBoxİşlemler.Controls.Add(this.btnKaydet);
            this.grpBoxİşlemler.Location = new System.Drawing.Point(12, 117);
            this.grpBoxİşlemler.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxİşlemler.Name = "grpBoxİşlemler";
            this.grpBoxİşlemler.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.grpBoxİşlemler.Size = new System.Drawing.Size(404, 77);
            this.grpBoxİşlemler.TabIndex = 12;
            this.grpBoxİşlemler.TabStop = false;
            this.grpBoxİşlemler.Text = "İşlemler";
            // 
            // btnGüncelle
            // 
            this.btnGüncelle.Image = global::RestoranOtomasyonu.Properties.Resources.repeat_update_refresh_reload_sync_icon_225556;
            this.btnGüncelle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGüncelle.Location = new System.Drawing.Point(266, 22);
            this.btnGüncelle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGüncelle.Name = "btnGüncelle";
            this.btnGüncelle.Size = new System.Drawing.Size(132, 49);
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
            this.btnSil.Location = new System.Drawing.Point(136, 22);
            this.btnSil.Margin = new System.Windows.Forms.Padding(4);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(123, 49);
            this.btnSil.TabIndex = 3;
            this.btnSil.Text = "Sil";
            this.btnSil.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.Image = global::RestoranOtomasyonu.Properties.Resources.Save_Icon_icon_icons_com_69139;
            this.btnKaydet.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKaydet.Location = new System.Drawing.Point(9, 22);
            this.btnKaydet.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(120, 49);
            this.btnKaydet.TabIndex = 0;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // groupÜrünBilgileri
            // 
            this.groupÜrünBilgileri.Controls.Add(this.txtKatagoriAdı);
            this.groupÜrünBilgileri.Controls.Add(this.lblKatagoriAdı);
            this.groupÜrünBilgileri.Location = new System.Drawing.Point(12, 12);
            this.groupÜrünBilgileri.Name = "groupÜrünBilgileri";
            this.groupÜrünBilgileri.Size = new System.Drawing.Size(404, 100);
            this.groupÜrünBilgileri.TabIndex = 13;
            this.groupÜrünBilgileri.TabStop = false;
            this.groupÜrünBilgileri.Text = "Ürün Bilgileri";
            // 
            // txtKatagoriAdı
            // 
            this.txtKatagoriAdı.Location = new System.Drawing.Point(101, 41);
            this.txtKatagoriAdı.Name = "txtKatagoriAdı";
            this.txtKatagoriAdı.Size = new System.Drawing.Size(100, 22);
            this.txtKatagoriAdı.TabIndex = 1;
            // 
            // lblKatagoriAdı
            // 
            this.lblKatagoriAdı.AutoSize = true;
            this.lblKatagoriAdı.Location = new System.Drawing.Point(6, 41);
            this.lblKatagoriAdı.Name = "lblKatagoriAdı";
            this.lblKatagoriAdı.Size = new System.Drawing.Size(89, 17);
            this.lblKatagoriAdı.TabIndex = 0;
            this.lblKatagoriAdı.Text = "Katagori Adı:";
            // 
            // gridTurler
            // 
            this.gridTurler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridTurler.Location = new System.Drawing.Point(12, 199);
            this.gridTurler.Name = "gridTurler";
            this.gridTurler.RowHeadersWidth = 51;
            this.gridTurler.RowTemplate.Height = 24;
            this.gridTurler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridTurler.Size = new System.Drawing.Size(404, 126);
            this.gridTurler.TabIndex = 14;
            this.gridTurler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridTurler_CellClick);
            // 
            // Urun_Turleri_Islemler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(453, 342);
            this.Controls.Add(this.gridTurler);
            this.Controls.Add(this.groupÜrünBilgileri);
            this.Controls.Add(this.grpBoxİşlemler);
            this.Name = "Urun_Turleri_Islemler";
            this.Text = "Urun_Turleri_Islemler";
            this.Load += new System.EventHandler(this.Urun_Turleri_Islemler_Load_1);
            this.grpBoxİşlemler.ResumeLayout(false);
            this.groupÜrünBilgileri.ResumeLayout(false);
            this.groupÜrünBilgileri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTurler)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBoxİşlemler;
        private System.Windows.Forms.Button btnGüncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.GroupBox groupÜrünBilgileri;
        private System.Windows.Forms.TextBox txtKatagoriAdı;
        private System.Windows.Forms.Label lblKatagoriAdı;
        private System.Windows.Forms.DataGridView gridTurler;
    }
}