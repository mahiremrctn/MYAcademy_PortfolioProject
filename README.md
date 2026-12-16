# MYAcademy Portfolio Project

ASP.NET Core MVC (.NET 9) ve Entity Framework Core (Code First) ile geliştirilmiş, **admin paneli üzerinden yönetilen dinamik kişisel portfolyo sitesi**.

Ana sayfadaki tüm içerikler (karşılama, hakkımda, yetenekler, deneyim, eğitim, projeler, iletişim ve sosyal medya bilgileri) SQL Server veritabanından gelir ve admin panelinden eklenip güncellenebilir. Ziyaretçilerin iletişim formundan gönderdiği mesajlar admin panelindeki gelen kutusuna düşer.

> Bu proje, M&Y Yazılım Akademi 12. dönem portfolyo case çalışması kapsamında geliştirilmiştir.

![Ana Sayfa](docs/screenshots/anasayfa.png)

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Backend | ASP.NET Core MVC (.NET 9), C# |
| Veri erişimi | Entity Framework Core 9 (Code First, Migrations) |
| Veritabanı | SQL Server (Express) |
| Arayüz | Razor Views, Bootstrap 5, Bootstrap Icons |
| Bildirimler | SweetAlert2 |

## Özellikler

### Ziyaretçi Tarafı (Ana Sayfa)
- **Karşılama (Hero):** Selamlama, başlık, açıklama ve görsel veritabanından gelir. Deneyim yılı ve yetenek sayısı rozetleri dinamiktir.
- **Hakkımda:** Açıklama, görsel ve dinamik istatistikler (deneyim yılı, aktif proje ve kategori sayısı).
- **Yetenekler:** Seviyelerine göre ilerleme çubuklarıyla listelenir.
- **Deneyim ve Eğitim:** Aktif kayıtlar tarih sırasıyla gösterilir.
- **Projeler:** Sadece aktif projeler listelenir. Kategoriye göre filtrelenebilir. GitHub linki olan projelerde kod yeni sekmede açılır.
- **İletişim:** İletişim bilgileri ve doğrulamalı iletişim formu. Gönderilen mesajlar veritabanına kaydedilir.
- **Sosyal medya:** Aktif sosyal medya linkleri hero ve footer alanında gösterilir.

### Admin Paneli (`/Admin`)
- **Dashboard:**
  - İstatistik kartları: toplam ve aktif proje, yetenek, deneyim, eğitim, toplam ve okunmamış mesaj
  - Son 7 günün mesaj grafiği ve okunma oranı
  - `GroupBy` ile kategori bazlı proje özeti
  - Son eklenen 3 proje
  - Son 5 mesaj (tıklanınca detay modalı açılır)
  - Hızlı erişim kısayolları
- **CRUD modülleri:** Hero, Hakkımda, Yetenekler, Deneyim, Eğitim, Kategoriler, Projeler, İletişim Bilgileri, Sosyal Medya.
- **Projeler:**
  - Kategori ilişkisi (Foreign Key + Navigation Property, `Include`)
  - `SelectList` ile kategori seçimi
  - Görsel yükleme (`IFormFile`; .jpg/.jpeg/.png/.webp, en fazla 2 MB)
  - Aktif/Pasif durumu
  - İsteğe bağlı GitHub linki
- **Gelen Kutusu:**
  - Mesajlar en yeniden eskiye sıralanır
  - Ad, e-posta, konu ve mesaj içinde arama
  - Bootstrap modal ile mesaj detayı
  - Okundu/okunmadı yönetimi
  - Onaylı silme
  - Sidebar'da okunmamış mesaj sayısı rozeti
- **Kullanıcı deneyimi:** Silme işlemlerinde onay penceresi, işlem sonrası bildirimler (TempData + SweetAlert2), Data Annotations ile sunucu ve istemci tarafı doğrulama.

## Ekran Görüntüleri

| Projeler (kategori filtresi) | Admin Dashboard |
|---|---|
| ![Projeler](docs/screenshots/projeler.png) | ![Dashboard](docs/screenshots/admin-dashboard.png) |

| Gelen Kutusu: mesaj detayı modalı | Silme onayı (SweetAlert2) |
|---|---|
| ![Gelen Kutusu](docs/screenshots/gelen-kutusu-modal.png) | ![Silme Onayı](docs/screenshots/silme-onayi.png) |

## Öne Çıkan Teknik Konular

| Konu | Projedeki kullanımı |
|---|---|
| İlişkili tablolar | `Project` → `Category` (Foreign Key + Navigation Property), listelerde `Include` |
| Doğrulama | Data Annotations (`Required`, `StringLength`, `Range`, `EmailAddress`, `Url`) + `ModelState.IsValid` |
| ViewModel | Dashboard verileri `DashboardViewModel` ile tek pakette taşınır |
| ViewComponent | Ana sayfa bölümleri ve admin layout parçaları (sidebar, navbar…) |
| Partial View | Mesaj detayı modalı (`_MessageModal`) hem gelen kutusunda hem dashboard'da kullanılır |
| PRG deseni | Tüm POST işlemlerinden sonra yönlendirme + TempData bildirimi |
| Güvenlik | `ValidateAntiForgeryToken`, Razor HTML encoding, `Url.IsLocalUrl` ile güvenli yönlendirme, dış linklerde `rel="noopener noreferrer"` |

## Özgün Katkı: Projelere GitHub Linki

Case'te istenenlere ek olarak projelere **isteğe bağlı GitHub linki** alanı eklendi:
- Admin panelinde proje ekleme ve düzenleme formlarına `[Url]` doğrulamalı link alanı eklendi.
- Ana sayfadaki proje kartında link varsa **"Kodu İncele"** düğmesi çıkar ve GitHub'ı yeni sekmede açar. Link yoksa ziyaretçiyi iletişim formuna yönlendiren **"Bilgi Al"** düğmesi gösterilir.
- Alan nullable olarak eklendiği için mevcut projeler migration sırasında korunmuştur.

**Neden?** Portfolyoyu inceleyen bir işverenin projenin kodunu tek tıkla görebilmesi, portfolyonun en temel amacıdır. Önceki "Projeyi İncele" düğmesi iletişim formuna gidiyordu; artık her düğme söylediği işi yapıyor.

Ek kullanıcı deneyimi iyileştirmeleri:
- Dashboard'daki son mesajlardan detay modalı açılabilir.
- Modalda "okundu" işaretlendikten sonra kullanıcı geldiği sayfaya (arama sonuçları dahil) geri döner.
- Admin navbar'ındaki bildirim zili okunmamış mesaj varsa işaret gösterir.

## Kurulum

### Gereksinimler
- .NET 9 SDK
- SQL Server veya SQL Server Express
- Visual Studio 2022 (önerilen)

### Adımlar
1. Repoyu klonlayın:
   ```bash
   git clone https://github.com/mahiremrctn/MYAcademy_PortfolioProject.git
   ```
2. Bağlantı dizesini kendi SQL Server'ınıza göre düzenleyin: `Context/PortfolioContext.cs` → `OnConfiguring` içindeki `UseSqlServer(...)`. Varsayılan değer `Server=.\SQLEXPRESS;Database=PortfolioDayDb;integrated security=true;...` şeklindedir.
3. Veritabanını migration'lardan oluşturun. Visual Studio'da **Package Manager Console**'da:
   ```powershell
   Update-Database
   ```
   veya terminalde (`dotnet-ef` aracı kuruluysa):
   ```bash
   dotnet ef database update
   ```
4. Projeyi çalıştırın (Visual Studio'da F5 veya `dotnet run`).
5. Ana sayfa kök adreste (`/`), admin paneli `/Admin` adresinde açılır. İçerikleri admin panelinden ekleyebilirsiniz.

## Proje Yapısı

```
Areas/Admin/            Admin paneli (controller'lar, view'lar, layout ViewComponent'leri)
Context/                PortfolioContext (DbContext)
Controllers/            Ziyaretçi tarafı (DefaultController: ana sayfa ve iletişim formu)
Entities/               Veritabanı tabloları (Project, Category, Message, Skill...)
Migrations/             EF Core migration geçmişi
Models/                 ViewModel'ler (DashboardViewModel, CategoryProjectCount)
NewFolder/ViewComponents/  Ana sayfa bölümlerinin ViewComponent sınıfları
Views/                  Ana sayfa ve bileşen view'ları
wwwroot/images/         Yüklenen görseller
```

## Bilinen Sınırlamalar ve Geliştirme Fikirleri
- Admin paneli için kimlik doğrulama (ASP.NET Core Identity) henüz eklenmedi.
- Bağlantı dizesi `appsettings.json`'a taşınabilir.
- Projeler için canlı demo linki ve detay sayfası eklenebilir.

## Geliştirici

**Mahir Emre Çetin** · [GitHub](https://github.com/mahiremrctn)
