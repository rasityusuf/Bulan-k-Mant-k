namespace Bulanık_Mantık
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
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDownHassaslik = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.numericUpDownKirlilik = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.numericUpDownMiktar = new System.Windows.Forms.NumericUpDown();
            this.button1 = new System.Windows.Forms.Button();
            this.listBoxKurallar = new System.Windows.Forms.ListBox();
            this.lblDonusHiziSonuc = new System.Windows.Forms.Label();
            this.lblSureSonuc = new System.Windows.Forms.Label();
            this.lblDeterjanSonuc = new System.Windows.Forms.Label();
            this.lblDonusHiziCentroid = new System.Windows.Forms.Label();
            this.lblSureCentroid = new System.Windows.Forms.Label();
            this.lblDeterjanCentroid = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHassaslik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownKirlilik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMiktar)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(6, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Hassaslık";
            // 
            // numericUpDownHassaslik
            // 
            this.numericUpDownHassaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numericUpDownHassaslik.Location = new System.Drawing.Point(128, 30);
            this.numericUpDownHassaslik.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDownHassaslik.Name = "numericUpDownHassaslik";
            this.numericUpDownHassaslik.Size = new System.Drawing.Size(36, 31);
            this.numericUpDownHassaslik.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(6, 89);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 29);
            this.label2.TabIndex = 0;
            this.label2.Text = "Kirlilik";
            // 
            // numericUpDownKirlilik
            // 
            this.numericUpDownKirlilik.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numericUpDownKirlilik.Location = new System.Drawing.Point(128, 87);
            this.numericUpDownKirlilik.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDownKirlilik.Name = "numericUpDownKirlilik";
            this.numericUpDownKirlilik.Size = new System.Drawing.Size(36, 31);
            this.numericUpDownKirlilik.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(6, 146);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 29);
            this.label3.TabIndex = 0;
            this.label3.Text = "Miktar";
            // 
            // numericUpDownMiktar
            // 
            this.numericUpDownMiktar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.numericUpDownMiktar.Location = new System.Drawing.Point(128, 144);
            this.numericUpDownMiktar.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDownMiktar.Name = "numericUpDownMiktar";
            this.numericUpDownMiktar.Size = new System.Drawing.Size(36, 31);
            this.numericUpDownMiktar.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.Location = new System.Drawing.Point(631, 370);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(153, 60);
            this.button1.TabIndex = 2;
            this.button1.Text = "Hesapla";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // listBoxKurallar
            // 
            this.listBoxKurallar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listBoxKurallar.FormattingEnabled = true;
            this.listBoxKurallar.ItemHeight = 17;
            this.listBoxKurallar.Location = new System.Drawing.Point(11, 200);
            this.listBoxKurallar.Name = "listBoxKurallar";
            this.listBoxKurallar.Size = new System.Drawing.Size(793, 157);
            this.listBoxKurallar.TabIndex = 3;
            // 
            // lblDonusHiziSonuc
            // 
            this.lblDonusHiziSonuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDonusHiziSonuc.Location = new System.Drawing.Point(196, 32);
            this.lblDonusHiziSonuc.Name = "lblDonusHiziSonuc";
            this.lblDonusHiziSonuc.Size = new System.Drawing.Size(291, 29);
            this.lblDonusHiziSonuc.TabIndex = 0;
            this.lblDonusHiziSonuc.Text = "Dönüş Hızı : ";
            // 
            // lblSureSonuc
            // 
            this.lblSureSonuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSureSonuc.Location = new System.Drawing.Point(196, 89);
            this.lblSureSonuc.Name = "lblSureSonuc";
            this.lblSureSonuc.Size = new System.Drawing.Size(291, 29);
            this.lblSureSonuc.TabIndex = 0;
            this.lblSureSonuc.Text = "Süre : ";
            // 
            // lblDeterjanSonuc
            // 
            this.lblDeterjanSonuc.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDeterjanSonuc.Location = new System.Drawing.Point(196, 146);
            this.lblDeterjanSonuc.Name = "lblDeterjanSonuc";
            this.lblDeterjanSonuc.Size = new System.Drawing.Size(291, 29);
            this.lblDeterjanSonuc.TabIndex = 0;
            this.lblDeterjanSonuc.Text = "Deterjan Miktarı : ";
            // 
            // lblDonusHiziCentroid
            // 
            this.lblDonusHiziCentroid.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDonusHiziCentroid.Location = new System.Drawing.Point(493, 32);
            this.lblDonusHiziCentroid.Name = "lblDonusHiziCentroid";
            this.lblDonusHiziCentroid.Size = new System.Drawing.Size(291, 29);
            this.lblDonusHiziCentroid.TabIndex = 0;
            this.lblDonusHiziCentroid.Text = "Dönüş Hızı (Centroid) : ";
            // 
            // lblSureCentroid
            // 
            this.lblSureCentroid.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSureCentroid.Location = new System.Drawing.Point(493, 89);
            this.lblSureCentroid.Name = "lblSureCentroid";
            this.lblSureCentroid.Size = new System.Drawing.Size(291, 29);
            this.lblSureCentroid.TabIndex = 0;
            this.lblSureCentroid.Text = "Süre (Centroid) : ";
            // 
            // lblDeterjanCentroid
            // 
            this.lblDeterjanCentroid.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDeterjanCentroid.Location = new System.Drawing.Point(493, 146);
            this.lblDeterjanCentroid.Name = "lblDeterjanCentroid";
            this.lblDeterjanCentroid.Size = new System.Drawing.Size(291, 29);
            this.lblDeterjanCentroid.TabIndex = 0;
            this.lblDeterjanCentroid.Text = "Deterjan (Centroid) : ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(816, 442);
            this.Controls.Add(this.listBoxKurallar);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.numericUpDownMiktar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.numericUpDownKirlilik);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numericUpDownHassaslik);
            this.Controls.Add(this.lblDeterjanCentroid);
            this.Controls.Add(this.lblSureCentroid);
            this.Controls.Add(this.lblDeterjanSonuc);
            this.Controls.Add(this.lblDonusHiziCentroid);
            this.Controls.Add(this.lblSureSonuc);
            this.Controls.Add(this.lblDonusHiziSonuc);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHassaslik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownKirlilik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMiktar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDownHassaslik;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numericUpDownKirlilik;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericUpDownMiktar;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListBox listBoxKurallar;
        private System.Windows.Forms.Label lblDonusHiziSonuc;
        private System.Windows.Forms.Label lblSureSonuc;
        private System.Windows.Forms.Label lblDeterjanSonuc;
        private System.Windows.Forms.Label lblDonusHiziCentroid;
        private System.Windows.Forms.Label lblSureCentroid;
        private System.Windows.Forms.Label lblDeterjanCentroid;
    }
}

