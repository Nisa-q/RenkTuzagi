namespace RenkTuzagi
{
    partial class SonucForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblKullanici = new System.Windows.Forms.Label();
            this.lblToplam = new System.Windows.Forms.Label();
            this.btnDosyaKaydet = new System.Windows.Forms.Button();
            this.btnTekrarOyna = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.chartPuan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblSeviye1 = new System.Windows.Forms.Label();
            this.lblSeviye2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartPuan)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.BackColor = System.Drawing.Color.White;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 24.1519F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblBaslik.Location = new System.Drawing.Point(123, 24);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(579, 71);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "OYUN TAMAMLANDI!";
            // 
            // lblKullanici
            // 
            this.lblKullanici.AutoSize = true;
            this.lblKullanici.Font = new System.Drawing.Font("Segoe UI Black", 11.8481F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKullanici.ForeColor = System.Drawing.Color.Maroon;
            this.lblKullanici.Location = new System.Drawing.Point(315, 95);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Size = new System.Drawing.Size(119, 36);
            this.lblKullanici.TabIndex = 1;
            this.lblKullanici.Text = "Oyuncu:";
            // 
            // lblToplam
            // 
            this.lblToplam.Font = new System.Drawing.Font("Segoe UI Black", 11.8481F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplam.Location = new System.Drawing.Point(509, 124);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Size = new System.Drawing.Size(223, 82);
            this.lblToplam.TabIndex = 4;
            this.lblToplam.Text = "Toplam Puan: 0/60";
            this.lblToplam.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnDosyaKaydet
            // 
            this.btnDosyaKaydet.BackColor = System.Drawing.Color.Thistle;
            this.btnDosyaKaydet.Location = new System.Drawing.Point(82, 625);
            this.btnDosyaKaydet.Name = "btnDosyaKaydet";
            this.btnDosyaKaydet.Size = new System.Drawing.Size(650, 44);
            this.btnDosyaKaydet.TabIndex = 5;
            this.btnDosyaKaydet.Text = "Sonucu Dosyaya Kaydet";
            this.btnDosyaKaydet.UseVisualStyleBackColor = false;
            // 
            // btnTekrarOyna
            // 
            this.btnTekrarOyna.BackColor = System.Drawing.Color.YellowGreen;
            this.btnTekrarOyna.Location = new System.Drawing.Point(82, 676);
            this.btnTekrarOyna.Name = "btnTekrarOyna";
            this.btnTekrarOyna.Size = new System.Drawing.Size(339, 51);
            this.btnTekrarOyna.TabIndex = 6;
            this.btnTekrarOyna.Text = "Tekrar Oyna";
            this.btnTekrarOyna.UseVisualStyleBackColor = false;
            // 
            // btnCikis
            // 
            this.btnCikis.Location = new System.Drawing.Point(383, 675);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(349, 52);
            this.btnCikis.TabIndex = 7;
            this.btnCikis.Text = "Çıkış Yap";
            this.btnCikis.UseVisualStyleBackColor = true;
            // 
            // chartPuan
            // 
            chartArea2.Name = "ChartArea1";
            this.chartPuan.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartPuan.Legends.Add(legend2);
            this.chartPuan.Location = new System.Drawing.Point(135, 220);
            this.chartPuan.Name = "chartPuan";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartPuan.Series.Add(series2);
            this.chartPuan.Size = new System.Drawing.Size(597, 384);
            this.chartPuan.TabIndex = 8;
            this.chartPuan.Text = "chart1";
            // 
            // lblSeviye1
            // 
            this.lblSeviye1.Font = new System.Drawing.Font("Segoe UI Black", 11.8481F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSeviye1.Location = new System.Drawing.Point(65, 124);
            this.lblSeviye1.Name = "lblSeviye1";
            this.lblSeviye1.Size = new System.Drawing.Size(203, 82);
            this.lblSeviye1.TabIndex = 2;
            this.lblSeviye1.Text = "1. Seviye: 0/30";
            this.lblSeviye1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSeviye2
            // 
            this.lblSeviye2.Font = new System.Drawing.Font("Segoe UI Black", 11.8481F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSeviye2.Location = new System.Drawing.Point(286, 124);
            this.lblSeviye2.Name = "lblSeviye2";
            this.lblSeviye2.Size = new System.Drawing.Size(217, 81);
            this.lblSeviye2.TabIndex = 3;
            this.lblSeviye2.Text = "2. Seviye: 0/30";
            this.lblSeviye2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SonucForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(826, 739);
            this.Controls.Add(this.chartPuan);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnTekrarOyna);
            this.Controls.Add(this.btnDosyaKaydet);
            this.Controls.Add(this.lblToplam);
            this.Controls.Add(this.lblSeviye2);
            this.Controls.Add(this.lblSeviye1);
            this.Controls.Add(this.lblKullanici);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SonucForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Renk Tuzağı - Sonuç";
            ((System.ComponentModel.ISupportInitialize)(this.chartPuan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.Label lblToplam;
        private System.Windows.Forms.Button btnDosyaKaydet;
        private System.Windows.Forms.Button btnTekrarOyna;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPuan;
        private System.Windows.Forms.Label lblSeviye1;
        private System.Windows.Forms.Label lblSeviye2;
    }
}