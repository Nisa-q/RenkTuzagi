namespace RenkTuzagi
{
    partial class OyunForm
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
            this.components = new System.ComponentModel.Container();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblKullanici = new System.Windows.Forms.Label();
            this.lblSeviye = new System.Windows.Forms.Label();
            this.lblSoru = new System.Windows.Forms.Label();
            this.lblPuan = new System.Windows.Forms.Label();
            this.lblSure = new System.Windows.Forms.Label();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.lblRenk = new System.Windows.Forms.Label();
            this.btnCevap1 = new System.Windows.Forms.Button();
            this.btnCevap2 = new System.Windows.Forms.Button();
            this.btnBasla = new System.Windows.Forms.Button();
            this.btnCevap3 = new System.Windows.Forms.Button();
            this.timerOyun = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuOyun = new System.Windows.Forms.ToolStripMenuItem();
            this.menuYenidenBaslat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCikis = new System.Windows.Forms.ToolStripMenuItem();
            this.menuYardim = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNasilOynanir = new System.Windows.Forms.ToolStripMenuItem();
            this.timer3 = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 24.1519F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.lblBaslik.Location = new System.Drawing.Point(277, 32);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(376, 71);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "RENK TUZAĞI";
            // 
            // lblKullanici
            // 
            this.lblKullanici.AutoSize = true;
            this.lblKullanici.Font = new System.Drawing.Font("Segoe UI", 10.93671F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKullanici.ForeColor = System.Drawing.Color.LightPink;
            this.lblKullanici.Location = new System.Drawing.Point(387, 103);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Size = new System.Drawing.Size(105, 35);
            this.lblKullanici.TabIndex = 1;
            this.lblKullanici.Text = "Oyuncu:";
            // 
            // lblSeviye
            // 
            this.lblSeviye.AutoSize = true;
            this.lblSeviye.Font = new System.Drawing.Font("Segoe UI", 11.8481F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSeviye.Location = new System.Drawing.Point(63, 116);
            this.lblSeviye.Name = "lblSeviye";
            this.lblSeviye.Size = new System.Drawing.Size(122, 36);
            this.lblSeviye.TabIndex = 3;
            this.lblSeviye.Text = "Seviye: 1";
            // 
            // lblSoru
            // 
            this.lblSoru.AutoSize = true;
            this.lblSoru.Font = new System.Drawing.Font("Segoe UI", 11.8481F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSoru.Location = new System.Drawing.Point(63, 162);
            this.lblSoru.Name = "lblSoru";
            this.lblSoru.Size = new System.Drawing.Size(128, 36);
            this.lblSoru.TabIndex = 2;
            this.lblSoru.Text = "Soru: 1/3";
            // 
            // lblPuan
            // 
            this.lblPuan.AutoSize = true;
            this.lblPuan.Font = new System.Drawing.Font("Segoe UI", 11.8481F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPuan.Location = new System.Drawing.Point(63, 208);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(106, 36);
            this.lblPuan.TabIndex = 5;
            this.lblPuan.Text = "Puan: 0";
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.Font = new System.Drawing.Font("Segoe UI", 11.8481F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSure.ForeColor = System.Drawing.Color.Red;
            this.lblSure.Location = new System.Drawing.Point(359, 279);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(185, 36);
            this.lblSure.TabIndex = 4;
            this.lblSure.Text = "Kalan süre: 10";
            this.lblSure.Visible = false;
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 11.8481F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAciklama.Location = new System.Drawing.Point(256, 336);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(375, 36);
            this.lblAciklama.TabIndex = 7;
            this.lblAciklama.Text = "Yazının gerçek rengini seçiniz.";
            // 
            // lblRenk
            // 
            this.lblRenk.BackColor = System.Drawing.Color.White;
            this.lblRenk.Font = new System.Drawing.Font("Segoe UI", 27.79747F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblRenk.ForeColor = System.Drawing.Color.BlueViolet;
            this.lblRenk.Location = new System.Drawing.Point(220, 372);
            this.lblRenk.Name = "lblRenk";
            this.lblRenk.Size = new System.Drawing.Size(500, 100);
            this.lblRenk.TabIndex = 6;
            this.lblRenk.Text = "HAZIR MISIN?";
            this.lblRenk.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCevap1
            // 
            this.btnCevap1.BackColor = System.Drawing.Color.Red;
            this.btnCevap1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCevap1.Location = new System.Drawing.Point(109, 475);
            this.btnCevap1.Name = "btnCevap1";
            this.btnCevap1.Size = new System.Drawing.Size(242, 54);
            this.btnCevap1.TabIndex = 8;
            this.btnCevap1.Text = "button1";
            this.btnCevap1.UseVisualStyleBackColor = false;
            // 
            // btnCevap2
            // 
            this.btnCevap2.BackColor = System.Drawing.Color.Cyan;
            this.btnCevap2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCevap2.Location = new System.Drawing.Point(347, 475);
            this.btnCevap2.Name = "btnCevap2";
            this.btnCevap2.Size = new System.Drawing.Size(242, 54);
            this.btnCevap2.TabIndex = 9;
            this.btnCevap2.Text = "button2";
            this.btnCevap2.UseVisualStyleBackColor = false;
            // 
            // btnBasla
            // 
            this.btnBasla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnBasla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBasla.Location = new System.Drawing.Point(109, 569);
            this.btnBasla.Name = "btnBasla";
            this.btnBasla.Size = new System.Drawing.Size(751, 75);
            this.btnBasla.TabIndex = 11;
            this.btnBasla.Text = "Oyuna Başla";
            this.btnBasla.UseVisualStyleBackColor = false;
            // 
            // btnCevap3
            // 
            this.btnCevap3.BackColor = System.Drawing.Color.Lime;
            this.btnCevap3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCevap3.Location = new System.Drawing.Point(585, 474);
            this.btnCevap3.Name = "btnCevap3";
            this.btnCevap3.Size = new System.Drawing.Size(255, 55);
            this.btnCevap3.TabIndex = 12;
            this.btnCevap3.Text = "button5";
            this.btnCevap3.UseVisualStyleBackColor = false;
            this.btnCevap3.Click += new System.EventHandler(this.btnCevap3_Click);
            // 
            // timerOyun
            // 
            this.timerOyun.Interval = 1000;
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(26, 26);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuOyun,
            this.menuYardim});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(976, 36);
            this.menuStrip1.TabIndex = 13;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuOyun
            // 
            this.menuOyun.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuYenidenBaslat,
            this.menuCikis});
            this.menuOyun.Name = "menuOyun";
            this.menuOyun.Size = new System.Drawing.Size(77, 32);
            this.menuOyun.Text = "Oyun";
            // 
            // menuYenidenBaslat
            // 
            this.menuYenidenBaslat.Name = "menuYenidenBaslat";
            this.menuYenidenBaslat.Size = new System.Drawing.Size(246, 36);
            this.menuYenidenBaslat.Text = "Yeniden Başlat";
            // 
            // menuCikis
            // 
            this.menuCikis.Name = "menuCikis";
            this.menuCikis.Size = new System.Drawing.Size(246, 36);
            this.menuCikis.Text = "Çıkış Yap";
            // 
            // menuYardim
            // 
            this.menuYardim.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuNasilOynanir});
            this.menuYardim.Name = "menuYardim";
            this.menuYardim.Size = new System.Drawing.Size(90, 32);
            this.menuYardim.Text = "Yardım";
            // 
            // menuNasilOynanir
            // 
            this.menuNasilOynanir.Name = "menuNasilOynanir";
            this.menuNasilOynanir.Size = new System.Drawing.Size(246, 36);
            this.menuNasilOynanir.Text = "NasıLOynanır?";
            // 
            // OyunForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(976, 739);
            this.Controls.Add(this.btnCevap3);
            this.Controls.Add(this.btnBasla);
            this.Controls.Add(this.btnCevap2);
            this.Controls.Add(this.btnCevap1);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.lblRenk);
            this.Controls.Add(this.lblPuan);
            this.Controls.Add(this.lblSure);
            this.Controls.Add(this.lblSeviye);
            this.Controls.Add(this.lblSoru);
            this.Controls.Add(this.lblKullanici);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.menuStrip1);
            this.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "OyunForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OyunForm";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.Label lblSeviye;
        private System.Windows.Forms.Label lblSoru;
        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Label lblRenk;
        private System.Windows.Forms.Button btnCevap1;
        private System.Windows.Forms.Button btnCevap2;
        private System.Windows.Forms.Button btnBasla;
        private System.Windows.Forms.Button btnCevap3;
        private System.Windows.Forms.Timer timerOyun;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuOyun;
        private System.Windows.Forms.ToolStripMenuItem menuYenidenBaslat;
        private System.Windows.Forms.ToolStripMenuItem menuCikis;
        private System.Windows.Forms.ToolStripMenuItem menuYardim;
        private System.Windows.Forms.ToolStripMenuItem menuNasilOynanir;
        private System.Windows.Forms.Timer timer3;
    }
}