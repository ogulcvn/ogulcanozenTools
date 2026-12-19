namespace ogulcanozenTools
{
    partial class anasayfa
    {
        /// <summary> 
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Bileşen Tasarımcısı üretimi kod

        /// <summary> 
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblSayfaİsmi = new System.Windows.Forms.Label();
            this.lblTarih = new System.Windows.Forms.Label();
            this.lblSistem = new System.Windows.Forms.Label();
            this.lblİslemciCekirdek = new System.Windows.Forms.Label();
            this.lblİslemciCekirdekSayisiGorunum = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblSayfaİsmi
            // 
            this.lblSayfaİsmi.AutoSize = true;
            this.lblSayfaİsmi.Font = new System.Drawing.Font("Century Gothic", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSayfaİsmi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblSayfaİsmi.Location = new System.Drawing.Point(368, 22);
            this.lblSayfaİsmi.Name = "lblSayfaİsmi";
            this.lblSayfaİsmi.Size = new System.Drawing.Size(174, 39);
            this.lblSayfaİsmi.TabIndex = 0;
            this.lblSayfaİsmi.Text = "Ana sayfa";
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTarih.ForeColor = System.Drawing.Color.White;
            this.lblTarih.Location = new System.Drawing.Point(34, 119);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(135, 21);
            this.lblTarih.TabIndex = 1;
            this.lblTarih.Text = "Tarih Yükleniliyor";
            // 
            // lblSistem
            // 
            this.lblSistem.AutoSize = true;
            this.lblSistem.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSistem.ForeColor = System.Drawing.Color.White;
            this.lblSistem.Location = new System.Drawing.Point(34, 154);
            this.lblSistem.Name = "lblSistem";
            this.lblSistem.Size = new System.Drawing.Size(189, 21);
            this.lblSistem.TabIndex = 2;
            this.lblSistem.Text = "Sistem Bilgisi Yükleniliyor";
            // 
            // lblİslemciCekirdek
            // 
            this.lblİslemciCekirdek.AutoSize = true;
            this.lblİslemciCekirdek.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblİslemciCekirdek.ForeColor = System.Drawing.Color.White;
            this.lblİslemciCekirdek.Location = new System.Drawing.Point(220, 189);
            this.lblİslemciCekirdek.Name = "lblİslemciCekirdek";
            this.lblİslemciCekirdek.Size = new System.Drawing.Size(209, 21);
            this.lblİslemciCekirdek.TabIndex = 3;
            this.lblİslemciCekirdek.Text = "Çekirdek Sayısı Yükleniliyor";
            // 
            // lblİslemciCekirdekSayisiGorunum
            // 
            this.lblİslemciCekirdekSayisiGorunum.AutoSize = true;
            this.lblİslemciCekirdekSayisiGorunum.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblİslemciCekirdekSayisiGorunum.ForeColor = System.Drawing.Color.White;
            this.lblİslemciCekirdekSayisiGorunum.Location = new System.Drawing.Point(34, 189);
            this.lblİslemciCekirdekSayisiGorunum.Name = "lblİslemciCekirdekSayisiGorunum";
            this.lblİslemciCekirdekSayisiGorunum.Size = new System.Drawing.Size(180, 21);
            this.lblİslemciCekirdekSayisiGorunum.TabIndex = 4;
            this.lblİslemciCekirdekSayisiGorunum.Text = "İşlemci çekirdek sayısı :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(536, 317);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "label1";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // anasayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(17)))), ((int)(((byte)(18)))));
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblİslemciCekirdekSayisiGorunum);
            this.Controls.Add(this.lblİslemciCekirdek);
            this.Controls.Add(this.lblSistem);
            this.Controls.Add(this.lblTarih);
            this.Controls.Add(this.lblSayfaİsmi);
            this.Name = "anasayfa";
            this.Size = new System.Drawing.Size(964, 553);
            this.Load += new System.EventHandler(this.anasayfa_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSayfaİsmi;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.Label lblSistem;
        private System.Windows.Forms.Label lblİslemciCekirdek;
        private System.Windows.Forms.Label lblİslemciCekirdekSayisiGorunum;
        private System.Windows.Forms.Label label1;
    }
}
