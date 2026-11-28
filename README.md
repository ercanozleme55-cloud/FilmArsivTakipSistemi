# Nexora - Film Arşiv ve Takip Sistemi

Görsel Programlama II dersi kapsamında C# Windows Forms ve SQL Server (LocalDB) kullanılarak geliştirilmiş masaüstü film arşiv uygulaması.

## Özellikler

- **Giriş ve Kayıt Sistemi:** Kullanıcıların kendi hesaplarıyla giriş yapıp kişisel arşivlerini yönetebilmeleri.
- **Film İşlemleri:** Film ekleme, güncelleme, silme, 10 üzerinden puan verme ve kişisel not ekleme.
- **Detaylı Kategorizasyon:** Filmleri tür, bağlı olduğu evren/seri (Marvel, Star Wars vb.) ve izleme moduna göre kaydetme.
- **Arama:** Film adı, evren/seri veya türe göre anlık filtreleme.
- **Ne İzlesem? (Karar Sihirbazı):** "İzlenecek" durumundaki filmler arasından seçilen ruh haline ve maksimum süreye göre rastgele film önerisi.

## Kullanılan Teknolojiler

- C# (.NET Framework - Windows Forms)
- Microsoft SQL Server LocalDB (`FilmArsivDB.mdf`)
- ADO.NET (`System.Data.SqlClient`)

## Kurulum ve Çalıştırma

1. Depoyu bilgisayara indirin veya klonlayın.
2. `FilmArsivSistemi.slnx` (veya `.sln`) dosyasını Visual Studio ile açın.
3. **F5** tuşuna basarak uygulamayı çalıştırın.
4. Test girişi için varsayılan hesabı kullanabilir veya yeni kayıt oluşturabilirsiniz:
   - **Kullanıcı Adı:** `admin`
   - **Şifre:** `1234`

## Hazırlayanlar
Nexora Grup Çalışması
