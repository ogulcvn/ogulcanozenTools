namespace ogulcanozenTools
{
    partial class Form1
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

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnKucult = new Bunifu.Framework.UI.BunifuImageButton();
            this.textHeader = new System.Windows.Forms.Label();
            this.btnKapat = new Bunifu.Framework.UI.BunifuImageButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.bunifuDragControl1 = new Bunifu.Framework.UI.BunifuDragControl(this.components);
            this.btnAnaSayfa = new Bunifu.Framework.UI.BunifuTileButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnProgramlar = new Bunifu.Framework.UI.BunifuTileButton();
            this.btnAraçlar = new Bunifu.Framework.UI.BunifuTileButton();
            this.programlar1 = new ogulcanozenTools.programlar();
            this.anasayfa1 = new ogulcanozenTools.anasayfa();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnKucult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnKapat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 5;
            this.bunifuElipse1.TargetControl = this;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.pnlHeader.Controls.Add(this.btnKucult);
            this.pnlHeader.Controls.Add(this.textHeader);
            this.pnlHeader.Controls.Add(this.btnKapat);
            this.pnlHeader.Controls.Add(this.pictureBox1);
            this.pnlHeader.Location = new System.Drawing.Point(0, 1);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1080, 30);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnKucult
            // 
            this.btnKucult.BackColor = System.Drawing.Color.Transparent;
            this.btnKucult.Image = ((System.Drawing.Image)(resources.GetObject("btnKucult.Image")));
            this.btnKucult.ImageActive = null;
            this.btnKucult.Location = new System.Drawing.Point(1010, 3);
            this.btnKucult.Name = "btnKucult";
            this.btnKucult.Size = new System.Drawing.Size(25, 25);
            this.btnKucult.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnKucult.TabIndex = 1;
            this.btnKucult.TabStop = false;
            this.btnKucult.Zoom = 10;
            this.btnKucult.Click += new System.EventHandler(this.btnKucult_Click);
            // 
            // textHeader
            // 
            this.textHeader.AutoSize = true;
            this.textHeader.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.textHeader.ForeColor = System.Drawing.Color.White;
            this.textHeader.Location = new System.Drawing.Point(54, 5);
            this.textHeader.Name = "textHeader";
            this.textHeader.Size = new System.Drawing.Size(77, 20);
            this.textHeader.TabIndex = 2;
            this.textHeader.Text = "| Araçlar";
            // 
            // btnKapat
            // 
            this.btnKapat.BackColor = System.Drawing.Color.Transparent;
            this.btnKapat.Image = ((System.Drawing.Image)(resources.GetObject("btnKapat.Image")));
            this.btnKapat.ImageActive = null;
            this.btnKapat.Location = new System.Drawing.Point(1038, 3);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(25, 25);
            this.btnKapat.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnKapat.TabIndex = 3;
            this.btnKapat.TabStop = false;
            this.btnKapat.Zoom = 10;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(73, 30);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // bunifuDragControl1
            // 
            this.bunifuDragControl1.Fixed = true;
            this.bunifuDragControl1.Horizontal = true;
            this.bunifuDragControl1.TargetControl = this.pnlHeader;
            this.bunifuDragControl1.Vertical = true;
            // 
            // btnAnaSayfa
            // 
            this.btnAnaSayfa.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.btnAnaSayfa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnAnaSayfa.color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnAnaSayfa.colorActive = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(53)))), ((int)(((byte)(204)))));
            this.btnAnaSayfa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnaSayfa.Font = new System.Drawing.Font("Century Gothic", 15.75F);
            this.btnAnaSayfa.ForeColor = System.Drawing.Color.White;
            this.btnAnaSayfa.Image = ((System.Drawing.Image)(resources.GetObject("btnAnaSayfa.Image")));
            this.btnAnaSayfa.ImagePosition = 20;
            this.btnAnaSayfa.ImageZoom = 50;
            this.btnAnaSayfa.LabelPosition = 41;
            this.btnAnaSayfa.LabelText = "Ana Sayfa";
            this.btnAnaSayfa.Location = new System.Drawing.Point(0, 2);
            this.btnAnaSayfa.Margin = new System.Windows.Forms.Padding(6);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Size = new System.Drawing.Size(116, 116);
            this.btnAnaSayfa.TabIndex = 1;
            this.btnAnaSayfa.Click += new System.EventHandler(this.btnAnaSayfa_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.panel1.Controls.Add(this.btnProgramlar);
            this.panel1.Controls.Add(this.btnAraçlar);
            this.panel1.Controls.Add(this.btnAnaSayfa);
            this.panel1.Location = new System.Drawing.Point(-1, 30);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(116, 556);
            this.panel1.TabIndex = 2;
            // 
            // btnProgramlar
            // 
            this.btnProgramlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnProgramlar.color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnProgramlar.colorActive = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(53)))), ((int)(((byte)(204)))));
            this.btnProgramlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProgramlar.Font = new System.Drawing.Font("Century Gothic", 15.75F);
            this.btnProgramlar.ForeColor = System.Drawing.Color.White;
            this.btnProgramlar.Image = ((System.Drawing.Image)(resources.GetObject("btnProgramlar.Image")));
            this.btnProgramlar.ImagePosition = 20;
            this.btnProgramlar.ImageZoom = 50;
            this.btnProgramlar.LabelPosition = 41;
            this.btnProgramlar.LabelText = "Programs";
            this.btnProgramlar.Location = new System.Drawing.Point(0, 243);
            this.btnProgramlar.Margin = new System.Windows.Forms.Padding(6);
            this.btnProgramlar.Name = "btnProgramlar";
            this.btnProgramlar.Size = new System.Drawing.Size(116, 116);
            this.btnProgramlar.TabIndex = 3;
            this.btnProgramlar.Click += new System.EventHandler(this.btnProgramlar_Click);
            // 
            // btnAraçlar
            // 
            this.btnAraçlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnAraçlar.color = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnAraçlar.colorActive = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(53)))), ((int)(((byte)(204)))));
            this.btnAraçlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAraçlar.Font = new System.Drawing.Font("Century Gothic", 15.75F);
            this.btnAraçlar.ForeColor = System.Drawing.Color.White;
            this.btnAraçlar.Image = ((System.Drawing.Image)(resources.GetObject("btnAraçlar.Image")));
            this.btnAraçlar.ImagePosition = 20;
            this.btnAraçlar.ImageZoom = 50;
            this.btnAraçlar.LabelPosition = 41;
            this.btnAraçlar.LabelText = "Araçlar";
            this.btnAraçlar.Location = new System.Drawing.Point(0, 121);
            this.btnAraçlar.Margin = new System.Windows.Forms.Padding(6);
            this.btnAraçlar.Name = "btnAraçlar";
            this.btnAraçlar.Size = new System.Drawing.Size(116, 116);
            this.btnAraçlar.TabIndex = 2;
            // 
            // programlar1
            // 
            this.programlar1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(17)))), ((int)(((byte)(18)))));
            this.programlar1.Location = new System.Drawing.Point(116, 33);
            this.programlar1.Name = "programlar1";
            this.programlar1.Size = new System.Drawing.Size(964, 553);
            this.programlar1.TabIndex = 3;
            // 
            // anasayfa1
            // 
            this.anasayfa1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(17)))), ((int)(((byte)(18)))));
            this.anasayfa1.Location = new System.Drawing.Point(116, 33);
            this.anasayfa1.Name = "anasayfa1";
            this.anasayfa1.Size = new System.Drawing.Size(964, 553);
            this.anasayfa1.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(17)))), ((int)(((byte)(18)))));
            this.ClientSize = new System.Drawing.Size(1075, 586);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.anasayfa1);
            this.Controls.Add(this.programlar1);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "ogulcanozenAraçlar";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnKucult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnKapat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label textHeader;
        private Bunifu.Framework.UI.BunifuImageButton btnKucult;
        private Bunifu.Framework.UI.BunifuImageButton btnKapat;
        private Bunifu.Framework.UI.BunifuDragControl bunifuDragControl1;
        private Bunifu.Framework.UI.BunifuTileButton btnAnaSayfa;
        private System.Windows.Forms.Panel panel1;
        private Bunifu.Framework.UI.BunifuTileButton btnAraçlar;
        private Bunifu.Framework.UI.BunifuTileButton btnProgramlar;
        private programlar programlar1;
        private anasayfa anasayfa1;
    }
}

