using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FilmArsivSistemi
{
    public partial class Anaform : Form
    {
        int seciliFilmID = 0;

        public Anaform()
        {
            InitializeComponent();
        }

        private void Anaform_Load(object sender, EventArgs e)
        {
            lblKullaniciBilgi.Text = "Hoş Geldiniz, " + Form1.AktifKullaniciAd;
            cmbTur.SelectedIndex = 0;
            cmbMod.SelectedIndex = 0;
            cmbDurum.SelectedIndex = 0;
            cmbSihirbazMod.SelectedIndex = 0;

            TabloStilAyarla();
            FilmleriListele();
        }

        private void TabloStilAyarla()
        {
            dgvFilmler.EnableHeadersVisualStyles = false;
            dgvFilmler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(229, 9, 20);
            dgvFilmler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFilmler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvFilmler.DefaultCellStyle.BackColor = Color.FromArgb(36, 36, 48);
            dgvFilmler.DefaultCellStyle.ForeColor = Color.WhiteSmoke;
            dgvFilmler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(65, 65, 85);
            dgvFilmler.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void FilmleriListele(string aramaMetni = "")
        {
            using (SqlConnection baglanti = new SqlConnection(Form1.BaglantiCumlesi))
            {
                string sorgu = @"SELECT FilmID, FilmAdi AS [Film Adı], Tur AS [Tür], EvrenSeri AS [Evren / Seri], 
                                 Mod AS [Ruh Hali], SureDakika AS [Süre (Dk)], Durum, Puan, Notlar 
                                 FROM Filmler WHERE KullaniciID = @kid";

                if (!string.IsNullOrWhiteSpace(aramaMetni))
                {
                    sorgu += " AND (FilmAdi LIKE @ara OR EvrenSeri LIKE @ara OR Tur LIKE @ara)";
                }

                sorgu += " ORDER BY FilmID DESC";

                using (SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti))
                {
                    da.SelectCommand.Parameters.AddWithValue("@kid", Form1.AktifKullaniciID);
                    if (!string.IsNullOrWhiteSpace(aramaMetni))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@ara", "%" + aramaMetni + "%");
                    }

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvFilmler.DataSource = dt;

                    if (dgvFilmler.Columns["FilmID"] != null)
                        dgvFilmler.Columns["FilmID"].Visible = false;
                }
            }
        }

        private void FormuTemizle()
        {
            seciliFilmID = 0;
            txtFilmAdi.Clear();
            txtEvrenSeri.Clear();
            txtNotlar.Clear();
            cmbTur.SelectedIndex = 0;
            cmbMod.SelectedIndex = 0;
            cmbDurum.SelectedIndex = 0;
            nudSure.Value = 120;
            nudPuan.Value = 8.0m;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFilmAdi.Text))
            {
                MessageBox.Show("Lütfen film adını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(Form1.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = @"INSERT INTO Filmler (KullaniciID, FilmAdi, Tur, EvrenSeri, Mod, SureDakika, Durum, Puan, Notlar) 
                                 VALUES (@kid, @ad, @tur, @evren, @mod, @sure, @durum, @puan, @not)";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@kid", Form1.AktifKullaniciID);
                    komut.Parameters.AddWithValue("@ad", txtFilmAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@tur", cmbTur.Text);
                    komut.Parameters.AddWithValue("@evren", txtEvrenSeri.Text.Trim());
                    komut.Parameters.AddWithValue("@mod", cmbMod.Text);
                    komut.Parameters.AddWithValue("@sure", Convert.ToInt32(nudSure.Value));
                    komut.Parameters.AddWithValue("@durum", cmbDurum.Text);
                    komut.Parameters.AddWithValue("@puan", nudPuan.Value);
                    komut.Parameters.AddWithValue("@not", txtNotlar.Text.Trim());

                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Film arşivinize eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            FilmleriListele();
        }

        private void dgvFilmler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvFilmler.Rows[e.RowIndex];
                seciliFilmID = Convert.ToInt32(satir.Cells["FilmID"].Value);
                txtFilmAdi.Text = satir.Cells["Film Adı"].Value.ToString();
                cmbTur.Text = satir.Cells["Tür"].Value.ToString();
                txtEvrenSeri.Text = satir.Cells["Evren / Seri"].Value.ToString();
                cmbMod.Text = satir.Cells["Ruh Hali"].Value.ToString();
                nudSure.Value = Convert.ToDecimal(satir.Cells["Süre (Dk)"].Value);
                cmbDurum.Text = satir.Cells["Durum"].Value.ToString();
                nudPuan.Value = Convert.ToDecimal(satir.Cells["Puan"].Value);
                txtNotlar.Text = satir.Cells["Notlar"].Value.ToString();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliFilmID == 0)
            {
                MessageBox.Show("Güncellemek için önce tablodan bir film seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(Form1.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = @"UPDATE Filmler SET FilmAdi=@ad, Tur=@tur, EvrenSeri=@evren, Mod=@mod, 
                                 SureDakika=@sure, Durum=@durum, Puan=@puan, Notlar=@not 
                                 WHERE FilmID=@fid AND KullaniciID=@kid";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@fid", seciliFilmID);
                    komut.Parameters.AddWithValue("@kid", Form1.AktifKullaniciID);
                    komut.Parameters.AddWithValue("@ad", txtFilmAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@tur", cmbTur.Text);
                    komut.Parameters.AddWithValue("@evren", txtEvrenSeri.Text.Trim());
                    komut.Parameters.AddWithValue("@mod", cmbMod.Text);
                    komut.Parameters.AddWithValue("@sure", Convert.ToInt32(nudSure.Value));
                    komut.Parameters.AddWithValue("@durum", cmbDurum.Text);
                    komut.Parameters.AddWithValue("@puan", nudPuan.Value);
                    komut.Parameters.AddWithValue("@not", txtNotlar.Text.Trim());

                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Film bilgileri güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FormuTemizle();
            FilmleriListele();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliFilmID == 0)
            {
                MessageBox.Show("Silmek için önce tablodan bir film seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show("Seçili filmi arşivden silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                using (SqlConnection baglanti = new SqlConnection(Form1.BaglantiCumlesi))
                {
                    baglanti.Open();
                    string sorgu = "DELETE FROM Filmler WHERE FilmID=@fid AND KullaniciID=@kid";
                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@fid", seciliFilmID);
                        komut.Parameters.AddWithValue("@kid", Form1.AktifKullaniciID);
                        komut.ExecuteNonQuery();
                    }
                }

                FormuTemizle();
                FilmleriListele();
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            FilmleriListele(txtArama.Text.Trim());
        }

        private void btnSihirbazOner_Click(object sender, EventArgs e)
        {
            using (SqlConnection baglanti = new SqlConnection(Form1.BaglantiCumlesi))
            {
                baglanti.Open();
                string sorgu = @"SELECT TOP 1 FilmAdi, Tur, EvrenSeri, SureDakika, Notlar 
                                 FROM Filmler 
                                 WHERE KullaniciID = @kid AND Durum = 'İzlenecek' AND SureDakika <= @maxSure";

                if (cmbSihirbazMod.Text != "Fark Etmez")
                {
                    sorgu += " AND Mod = @mod";
                }

                sorgu += " ORDER BY NEWID()";

                using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@kid", Form1.AktifKullaniciID);
                    komut.Parameters.AddWithValue("@maxSure", Convert.ToInt32(nudSihirbazMaxSure.Value));
                    if (cmbSihirbazMod.Text != "Fark Etmez")
                    {
                        komut.Parameters.AddWithValue("@mod", cmbSihirbazMod.Text);
                    }

                    SqlDataReader oku = komut.ExecuteReader();
                    if (oku.Read())
                    {
                        string mesaj = $"🎬 Önerilen Film: {oku["FilmAdi"]}\n" +
                                       $"📂 Tür: {oku["Tur"]} | Evren: {oku["EvrenSeri"]}\n" +
                                       $"⏱️ Süre: {oku["SureDakika"]} Dakika\n" +
                                       $"📝 Notun: {oku["Notlar"]}";

                        MessageBox.Show(mesaj, "✨ Nexora Karar Sihirbazı Önerisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Seçtiğiniz moda ve süreye uygun 'İzlenecek' durumunda bir film bulunamadı. Yeni filmler eklemeyi veya kriterleri esnetmeyi deneyin!", "Sonuç Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void Anaform_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}