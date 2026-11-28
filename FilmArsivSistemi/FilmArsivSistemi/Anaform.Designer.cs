namespace FilmArsivSistemi
{
    partial class Anaform
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblKullaniciBilgi = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.grpFilmForm = new System.Windows.Forms.GroupBox();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.txtNotlar = new System.Windows.Forms.TextBox();
            this.lblNotlar = new System.Windows.Forms.Label();
            this.nudPuan = new System.Windows.Forms.NumericUpDown();
            this.lblPuan = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.nudSure = new System.Windows.Forms.NumericUpDown();
            this.lblSure = new System.Windows.Forms.Label();
            this.cmbMod = new System.Windows.Forms.ComboBox();
            this.lblMod = new System.Windows.Forms.Label();
            this.txtEvrenSeri = new System.Windows.Forms.TextBox();
            this.lblEvrenSeri = new System.Windows.Forms.Label();
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.lblTur = new System.Windows.Forms.Label();
            this.txtFilmAdi = new System.Windows.Forms.TextBox();
            this.lblFilmAdi = new System.Windows.Forms.Label();
            this.grpSihirbaz = new System.Windows.Forms.GroupBox();
            this.btnSihirbazOner = new System.Windows.Forms.Button();
            this.nudSihirbazMaxSure = new System.Windows.Forms.NumericUpDown();
            this.lblSihirbazSure = new System.Windows.Forms.Label();
            this.cmbSihirbazMod = new System.Windows.Forms.ComboBox();
            this.lblSihirbazMod = new System.Windows.Forms.Label();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.lblArama = new System.Windows.Forms.Label();
            this.dgvFilmler = new System.Windows.Forms.DataGridView();
            this.pnlUst.SuspendLayout();
            this.grpFilmForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPuan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSure)).BeginInit();
            this.grpSihirbaz.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSihirbazMaxSure)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFilmler)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(24)))));
            this.pnlUst.Controls.Add(this.lblKullaniciBilgi);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1124, 55);
            this.pnlUst.TabIndex = 0;
            // 
            // lblKullaniciBilgi
            // 
            this.lblKullaniciBilgi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKullaniciBilgi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKullaniciBilgi.ForeColor = System.Drawing.Color.Silver;
            this.lblKullaniciBilgi.Location = new System.Drawing.Point(820, 17);
            this.lblKullaniciBilgi.Name = "lblKullaniciBilgi";
            this.lblKullaniciBilgi.Size = new System.Drawing.Size(285, 22);
            this.lblKullaniciBilgi.TabIndex = 1;
            this.lblKullaniciBilgi.Text = "Hoş Geldiniz, Nexora";
            this.lblKullaniciBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.lblBaslik.Location = new System.Drawing.Point(18, 12);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(242, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "NEXORA FİLM ARŞİVİ";
            // 
            // grpFilmForm
            // 
            this.grpFilmForm.Controls.Add(this.btnTemizle);
            this.grpFilmForm.Controls.Add(this.btnSil);
            this.grpFilmForm.Controls.Add(this.btnGuncelle);
            this.grpFilmForm.Controls.Add(this.btnEkle);
            this.grpFilmForm.Controls.Add(this.txtNotlar);
            this.grpFilmForm.Controls.Add(this.lblNotlar);
            this.grpFilmForm.Controls.Add(this.nudPuan);
            this.grpFilmForm.Controls.Add(this.lblPuan);
            this.grpFilmForm.Controls.Add(this.cmbDurum);
            this.grpFilmForm.Controls.Add(this.lblDurum);
            this.grpFilmForm.Controls.Add(this.nudSure);
            this.grpFilmForm.Controls.Add(this.lblSure);
            this.grpFilmForm.Controls.Add(this.cmbMod);
            this.grpFilmForm.Controls.Add(this.lblMod);
            this.grpFilmForm.Controls.Add(this.txtEvrenSeri);
            this.grpFilmForm.Controls.Add(this.lblEvrenSeri);
            this.grpFilmForm.Controls.Add(this.cmbTur);
            this.grpFilmForm.Controls.Add(this.lblTur);
            this.grpFilmForm.Controls.Add(this.txtFilmAdi);
            this.grpFilmForm.Controls.Add(this.lblFilmAdi);
            this.grpFilmForm.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpFilmForm.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.grpFilmForm.Location = new System.Drawing.Point(18, 68);
            this.grpFilmForm.Name = "grpFilmForm";
            this.grpFilmForm.Size = new System.Drawing.Size(340, 560);
            this.grpFilmForm.TabIndex = 1;
            this.grpFilmForm.TabStop = false;
            this.grpFilmForm.Text = "Film Bilgileri & İşlemler";
            // 
            // btnTemizle
            // 
            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(85)))));
            this.btnTemizle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Location = new System.Drawing.Point(175, 505);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(145, 36);
            this.btnTemizle.TabIndex = 19;
            this.btnTemizle.Text = "Formu Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Location = new System.Drawing.Point(18, 505);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(145, 36);
            this.btnSil.TabIndex = 18;
            this.btnSil.Text = "Seçili Filmi Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(115)))), ((int)(((byte)(190)))));
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Location = new System.Drawing.Point(175, 460);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(145, 36);
            this.btnGuncelle.TabIndex = 17;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Location = new System.Drawing.Point(18, 460);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(145, 36);
            this.btnEkle.TabIndex = 16;
            this.btnEkle.Text = "Arşive Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // txtNotlar
            // 
            this.txtNotlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.txtNotlar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNotlar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNotlar.ForeColor = System.Drawing.Color.White;
            this.txtNotlar.Location = new System.Drawing.Point(18, 378);
            this.txtNotlar.Multiline = true;
            this.txtNotlar.Name = "txtNotlar";
            this.txtNotlar.Size = new System.Drawing.Size(302, 65);
            this.txtNotlar.TabIndex = 15;
            // 
            // lblNotlar
            // 
            this.lblNotlar.AutoSize = true;
            this.lblNotlar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNotlar.Location = new System.Drawing.Point(18, 358);
            this.lblNotlar.Name = "lblNotlar";
            this.lblNotlar.Size = new System.Drawing.Size(89, 15);
            this.lblNotlar.TabIndex = 14;
            this.lblNotlar.Text = "Kişisel Notlar:";
            // 
            // nudPuan
            // 
            this.nudPuan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.nudPuan.DecimalPlaces = 1;
            this.nudPuan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudPuan.ForeColor = System.Drawing.Color.White;
            this.nudPuan.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.nudPuan.Location = new System.Drawing.Point(175, 318);
            this.nudPuan.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.nudPuan.Name = "nudPuan";
            this.nudPuan.Size = new System.Drawing.Size(145, 25);
            this.nudPuan.TabIndex = 13;
            this.nudPuan.Value = new decimal(new int[] { 8, 0, 0, 0 });
            // 
            // lblPuan
            // 
            this.lblPuan.AutoSize = true;
            this.lblPuan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPuan.Location = new System.Drawing.Point(175, 298);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(76, 15);
            this.lblPuan.TabIndex = 12;
            this.lblPuan.Text = "Puan (0 - 10):";
            // 
            // cmbDurum
            // 
            this.cmbDurum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDurum.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDurum.ForeColor = System.Drawing.Color.White;
            this.cmbDurum.FormattingEnabled = true;
            this.cmbDurum.Items.AddRange(new object[] { "İzlendi", "İzlenecek", "Yarım Kaldı" });
            this.cmbDurum.Location = new System.Drawing.Point(18, 318);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(145, 25);
            this.cmbDurum.TabIndex = 11;
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDurum.Location = new System.Drawing.Point(18, 298);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(85, 15);
            this.lblDurum.TabIndex = 10;
            this.lblDurum.Text = "İzleme Durumu:";
            // 
            // nudSure
            // 
            this.nudSure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.nudSure.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudSure.ForeColor = System.Drawing.Color.White;
            this.nudSure.Location = new System.Drawing.Point(175, 258);
            this.nudSure.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            this.nudSure.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSure.Name = "nudSure";
            this.nudSure.Size = new System.Drawing.Size(145, 25);
            this.nudSure.TabIndex = 9;
            this.nudSure.Value = new decimal(new int[] { 120, 0, 0, 0 });
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSure.Location = new System.Drawing.Point(175, 238);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(64, 15);
            this.lblSure.TabIndex = 8;
            this.lblSure.Text = "Süre (Dk):";
            // 
            // cmbMod
            // 
            this.cmbMod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.cmbMod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMod.ForeColor = System.Drawing.Color.White;
            this.cmbMod.FormattingEnabled = true;
            this.cmbMod.Items.AddRange(new object[] { "Heyecanlı / Aksiyon", "Kafa Dağıtmalık / Eğlenceli", "Duygusal / Derin", "Gerilim / Gizem", "İlham Verici" });
            this.cmbMod.Location = new System.Drawing.Point(18, 258);
            this.cmbMod.Name = "cmbMod";
            this.cmbMod.Size = new System.Drawing.Size(145, 25);
            this.cmbMod.TabIndex = 7;
            // 
            // lblMod
            // 
            this.lblMod.AutoSize = true;
            this.lblMod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMod.Location = new System.Drawing.Point(18, 238);
            this.lblMod.Name = "lblMod";
            this.lblMod.Size = new System.Drawing.Size(82, 15);
            this.lblMod.TabIndex = 6;
            this.lblMod.Text = "Ruh Hali / Mod:";
            // 
            // txtEvrenSeri
            // 
            this.txtEvrenSeri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.txtEvrenSeri.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEvrenSeri.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEvrenSeri.ForeColor = System.Drawing.Color.White;
            this.txtEvrenSeri.Location = new System.Drawing.Point(18, 198);
            this.txtEvrenSeri.Name = "txtEvrenSeri";
            this.txtEvrenSeri.Size = new System.Drawing.Size(302, 25);
            this.txtEvrenSeri.TabIndex = 5;
            // 
            // lblEvrenSeri
            // 
            this.lblEvrenSeri.AutoSize = true;
            this.lblEvrenSeri.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEvrenSeri.Location = new System.Drawing.Point(18, 178);
            this.lblEvrenSeri.Name = "lblEvrenSeri";
            this.lblEvrenSeri.Size = new System.Drawing.Size(142, 15);
            this.lblEvrenSeri.TabIndex = 4;
            this.lblEvrenSeri.Text = "Evren / Seri (Örn: Marvel):";
            // 
            // cmbTur
            // 
            this.cmbTur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTur.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbTur.ForeColor = System.Drawing.Color.White;
            this.cmbTur.FormattingEnabled = true;
            this.cmbTur.Items.AddRange(new object[] { "Bilim Kurgu", "Aksiyon", "Dram", "Komedi", "Korku / Gerilim", "Animasyon", "Suç / Polisiye", "Fantastik", "Belgesel" });
            this.cmbTur.Location = new System.Drawing.Point(18, 138);
            this.cmbTur.Name = "cmbTur";
            this.cmbTur.Size = new System.Drawing.Size(302, 25);
            this.cmbTur.TabIndex = 3;
            // 
            // lblTur
            // 
            this.lblTur.AutoSize = true;
            this.lblTur.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTur.Location = new System.Drawing.Point(18, 118);
            this.lblTur.Name = "lblTur";
            this.lblTur.Size = new System.Drawing.Size(30, 15);
            this.lblTur.TabIndex = 2;
            this.lblTur.Text = "Tür:";
            // 
            // txtFilmAdi
            // 
            this.txtFilmAdi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.txtFilmAdi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFilmAdi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFilmAdi.ForeColor = System.Drawing.Color.White;
            this.txtFilmAdi.Location = new System.Drawing.Point(18, 75);
            this.txtFilmAdi.Name = "txtFilmAdi";
            this.txtFilmAdi.Size = new System.Drawing.Size(302, 25);
            this.txtFilmAdi.TabIndex = 1;
            // 
            // lblFilmAdi
            // 
            this.lblFilmAdi.AutoSize = true;
            this.lblFilmAdi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFilmAdi.Location = new System.Drawing.Point(18, 55);
            this.lblFilmAdi.Name = "lblFilmAdi";
            this.lblFilmAdi.Size = new System.Drawing.Size(55, 15);
            this.lblFilmAdi.TabIndex = 0;
            this.lblFilmAdi.Text = "Film Adı:";
            // 
            // grpSihirbaz
            // 
            this.grpSihirbaz.Controls.Add(this.btnSihirbazOner);
            this.grpSihirbaz.Controls.Add(this.nudSihirbazMaxSure);
            this.grpSihirbaz.Controls.Add(this.lblSihirbazSure);
            this.grpSihirbaz.Controls.Add(this.cmbSihirbazMod);
            this.grpSihirbaz.Controls.Add(this.lblSihirbazMod);
            this.grpSihirbaz.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.grpSihirbaz.ForeColor = System.Drawing.Color.Gold;
            this.grpSihirbaz.Location = new System.Drawing.Point(375, 68);
            this.grpSihirbaz.Name = "grpSihirbaz";
            this.grpSihirbaz.Size = new System.Drawing.Size(730, 82);
            this.grpSihirbaz.TabIndex = 2;
            this.grpSihirbaz.TabStop = false;
            this.grpSihirbaz.Text = "✨ Ne İzlesem? - Akıllı Karar Sihirbazı (İzlenecekler Arasından Önerir)";
            // 
            // btnSihirbazOner
            // 
            this.btnSihirbazOner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.btnSihirbazOner.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSihirbazOner.FlatAppearance.BorderSize = 0;
            this.btnSihirbazOner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSihirbazOner.ForeColor = System.Drawing.Color.Black;
            this.btnSihirbazOner.Location = new System.Drawing.Point(515, 32);
            this.btnSihirbazOner.Name = "btnSihirbazOner";
            this.btnSihirbazOner.Size = new System.Drawing.Size(195, 32);
            this.btnSihirbazOner.TabIndex = 4;
            this.btnSihirbazOner.Text = "Bana Film Öner!";
            this.btnSihirbazOner.UseVisualStyleBackColor = false;
            this.btnSihirbazOner.Click += new System.EventHandler(this.btnSihirbazOner_Click);
            // 
            // nudSihirbazMaxSure
            // 
            this.nudSihirbazMaxSure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.nudSihirbazMaxSure.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudSihirbazMaxSure.ForeColor = System.Drawing.Color.White;
            this.nudSihirbazMaxSure.Location = new System.Drawing.Point(395, 35);
            this.nudSihirbazMaxSure.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            this.nudSihirbazMaxSure.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            this.nudSihirbazMaxSure.Name = "nudSihirbazMaxSure";
            this.nudSihirbazMaxSure.Size = new System.Drawing.Size(95, 25);
            this.nudSihirbazMaxSure.TabIndex = 3;
            this.nudSihirbazMaxSure.Value = new decimal(new int[] { 150, 0, 0, 0 });
            // 
            // lblSihirbazSure
            // 
            this.lblSihirbazSure.AutoSize = true;
            this.lblSihirbazSure.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSihirbazSure.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblSihirbazSure.Location = new System.Drawing.Point(295, 39);
            this.lblSihirbazSure.Name = "lblSihirbazSure";
            this.lblSihirbazSure.Size = new System.Drawing.Size(95, 15);
            this.lblSihirbazSure.TabIndex = 2;
            this.lblSihirbazSure.Text = "Max Süre (Dk):";
            // 
            // cmbSihirbazMod
            // 
            this.cmbSihirbazMod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.cmbSihirbazMod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSihirbazMod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSihirbazMod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSihirbazMod.ForeColor = System.Drawing.Color.White;
            this.cmbSihirbazMod.FormattingEnabled = true;
            this.cmbSihirbazMod.Items.AddRange(new object[] { "Fark Etmez", "Heyecanlı / Aksiyon", "Kafa Dağıtmalık / Eğlenceli", "Duygusal / Derin", "Gerilim / Gizem", "İlham Verici" });
            this.cmbSihirbazMod.Location = new System.Drawing.Point(95, 35);
            this.cmbSihirbazMod.Name = "cmbSihirbazMod";
            this.cmbSihirbazMod.Size = new System.Drawing.Size(180, 25);
            this.cmbSihirbazMod.TabIndex = 1;
            // 
            // lblSihirbazMod
            // 
            this.lblSihirbazMod.AutoSize = true;
            this.lblSihirbazMod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSihirbazMod.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblSihirbazMod.Location = new System.Drawing.Point(15, 39);
            this.lblSihirbazMod.Name = "lblSihirbazMod";
            this.lblSihirbazMod.Size = new System.Drawing.Size(74, 15);
            this.lblSihirbazMod.TabIndex = 0;
            this.lblSihirbazMod.Text = "Modun Ne?:";
            // 
            // txtArama
            // 
            this.txtArama.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.txtArama.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtArama.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtArama.ForeColor = System.Drawing.Color.White;
            this.txtArama.Location = new System.Drawing.Point(555, 165);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(550, 25);
            this.txtArama.TabIndex = 4;
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);
            // 
            // lblArama
            // 
            this.lblArama.AutoSize = true;
            this.lblArama.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblArama.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblArama.Location = new System.Drawing.Point(375, 168);
            this.lblArama.Name = "lblArama";
            this.lblArama.Size = new System.Drawing.Size(172, 17);
            this.lblArama.TabIndex = 3;
            this.lblArama.Text = "Arşivde Ara (Ad / Evren):";
            // 
            // dgvFilmler
            // 
            this.dgvFilmler.AllowUserToAddRows = false;
            this.dgvFilmler.AllowUserToDeleteRows = false;
            this.dgvFilmler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFilmler.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(42)))));
            this.dgvFilmler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFilmler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFilmler.Location = new System.Drawing.Point(375, 202);
            this.dgvFilmler.MultiSelect = false;
            this.dgvFilmler.Name = "dgvFilmler";
            this.dgvFilmler.ReadOnly = true;
            this.dgvFilmler.RowHeadersVisible = false;
            this.dgvFilmler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFilmler.Size = new System.Drawing.Size(730, 426);
            this.dgvFilmler.TabIndex = 5;
            this.dgvFilmler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFilmler_CellClick);
            // 
            // Anaform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(1124, 646);
            this.Controls.Add(this.dgvFilmler);
            this.Controls.Add(this.txtArama);
            this.Controls.Add(this.lblArama);
            this.Controls.Add(this.grpSihirbaz);
            this.Controls.Add(this.grpFilmForm);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Anaform";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nexora Film Arşiv Sistemi - Ana Yönetim Paneli";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Anaform_FormClosed);
            this.Load += new System.EventHandler(this.Anaform_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.grpFilmForm.ResumeLayout(false);
            this.grpFilmForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPuan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSure)).EndInit();
            this.grpSihirbaz.ResumeLayout(false);
            this.grpSihirbaz.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSihirbazMaxSure)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFilmler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblKullaniciBilgi;
        private System.Windows.Forms.GroupBox grpFilmForm;
        private System.Windows.Forms.TextBox txtFilmAdi;
        private System.Windows.Forms.Label lblFilmAdi;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.TextBox txtEvrenSeri;
        private System.Windows.Forms.Label lblEvrenSeri;
        private System.Windows.Forms.ComboBox cmbMod;
        private System.Windows.Forms.Label lblMod;
        private System.Windows.Forms.NumericUpDown nudSure;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.NumericUpDown nudPuan;
        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.TextBox txtNotlar;
        private System.Windows.Forms.Label lblNotlar;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.GroupBox grpSihirbaz;
        private System.Windows.Forms.Label lblSihirbazMod;
        private System.Windows.Forms.ComboBox cmbSihirbazMod;
        private System.Windows.Forms.Label lblSihirbazSure;
        private System.Windows.Forms.NumericUpDown nudSihirbazMaxSure;
        private System.Windows.Forms.Button btnSihirbazOner;
        private System.Windows.Forms.Label lblArama;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.DataGridView dgvFilmler;
    }
}