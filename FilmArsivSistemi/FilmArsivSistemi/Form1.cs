using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FilmArsivSistemi
{
    public partial class Form1 : Form
    {
        // Tüm formlardan erişilebilecek ortak bağlantı ve aktif kullanıcı bilgileri
        public static string BaglantiCumlesi = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\FilmArsivDB.mdf;Integrated Security=True";
        public static int AktifKullaniciID = 0;
        public static string AktifKullaniciAd = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre alanlarını doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
                {
                    baglanti.Open();
                    string sorgu = "SELECT KullaniciID, AdSoyad FROM Kullanicilar WHERE KullaniciAdi=@kadi AND Sifre=@sifre";
                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@kadi", kAdi);
                        komut.Parameters.AddWithValue("@sifre", sifre);

                        SqlDataReader oku = komut.ExecuteReader();
                        if (oku.Read())
                        {
                            AktifKullaniciID = Convert.ToInt32(oku["KullaniciID"]);
                            AktifKullaniciAd = oku["AdSoyad"].ToString();

                            Anaform anaEkran = new Anaform();
                            anaEkran.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            string kAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Kayıt olmak için yukarıdaki kutulara yeni bir kullanıcı adı ve şifre yazın.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SqlConnection baglanti = new SqlConnection(BaglantiCumlesi))
                {
                    baglanti.Open();
                    string ekleSorgu = "INSERT INTO Kullanicilar (KullaniciAdi, Sifre, AdSoyad) VALUES (@kadi, @sifre, @ad)";
                    using (SqlCommand komut = new SqlCommand(ekleSorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@kadi", kAdi);
                        komut.Parameters.AddWithValue("@sifre", sifre);
                        komut.Parameters.AddWithValue("@ad", kAdi);

                        komut.ExecuteNonQuery();
                        MessageBox.Show("Kayıt başarıyla oluşturuldu! Şimdi 'Giriş Yap' butonuna basabilirsiniz.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                    MessageBox.Show("Bu kullanıcı adı zaten alınmış, farklı bir kullanıcı adı deneyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}