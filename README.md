<h1 align="center">🏥 Hastane Yönetim ve Randevu Sistemi (Hospital Management System)</h1>

<p align="center">
  <strong>N-Tier Architecture Hospital Management and Appointment Booking Web Application</strong><br>
  Developed using .NET 10 MVC, Entity Framework Core, SQL Server, and Reporting tools.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/C%23-Language-239120?style=for-the-badge&logo=c-sharp&logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/SQL%20Server-2022-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET MVC" />
</p>

<p align="center">
  <a href="#-türkçe">🇹🇷 Türkçe</a> • <a href="#-english">🇬🇧 English</a>
</p>

---

# 📸 Screenshots / Ekran Görüntüleri

### 🖥️ Admin Dashboard (Yönetici Kontrol Paneli)
<p align="center">
  <img src="HastaneProjesiScreenshot/AdminDashboard.png" width="850" alt="Admin Dashboard" />
</p>

### 🩺 Branch Management (Branş Yönetimi)
<p align="center">
  <img src="HastaneProjesiScreenshot/BransYonetimi.png" width="850" alt="Branch Management" />
</p>

### 👥 Patient Directory (Hasta Listesi)
<p align="center">
  <img src="HastaneProjesiScreenshot/HastaListesi.png" width="850" alt="Patient Directory" />
</p>

### 👩‍⚕️ Doctor List (Hekimlerimiz)
<p align="center">
  <img src="HastaneProjesiScreenshot/Hekimlerimiz.png" width="850" alt="Doctor List" />
</p>

### 📅 Booking Appointment (Randevu Oluşturma)
<p align="center">
  <img src="HastaneProjesiScreenshot/RandevuOlusturma.png" width="850" alt="Booking Appointment" />
</p>

### 📋 My Appointments (Randevularım)
<p align="center">
  <img src="HastaneProjesiScreenshot/randevularim.png" width="850" alt="My Appointments" />
</p>

---

# 🇹🇷 Türkçe

## 📝 Proje Hakkında
Bu proje, **SoftITO Backend Developer Akademi** eğitimi kapsamında geliştirilen **3. projedir**. N-Tier (Çok Katmanlı) mimari prensiplerine uygun olarak tasarlanan sistem, bir hastanenin hekim, departman, hasta ve randevu süreçlerini dijital ortamda yönetmesini sağlar.

## 🛠️ Kullanılan Teknolojiler
- **Framework:** ASP.NET Core 10.0 MVC
- **Database Access:** Entity Framework Core 10.0 (Code First)
- **Database:** Microsoft SQL Server
- **Reporting & File Export:** 
  - `ClosedXML` (Excel formatında veri aktarımı)
  - `PdfSharpCore` (PDF formatında randevu raporu oluşturma)
- **UI:** Bootstrap 5, HTML5, CSS3, JavaScript

## 🏗️ Katmanlı Mimari Yapısı (N-Tier Architecture)
- **HastaneYonetimiNTier.Model:** Veri tabanı tablolarına karşılık gelen varlık (Entity) modelleri, View Model'ler ve sistem genelinde kullanılan enum'lar (örneğin randevu durumu).
- **HastaneYonetimiNTier.Data:** DbContext sınıfı, veritabanı konfigürasyonları, ilişkilerin yapılandırılması (Fluent API) ve EF Core Migrations dosyaları.
- **HastaneYonetimiNTier.UI:** Sunum katmanı. Controller'lar, View'lar (Razor Pages), kullanıcı girişi/oturum yönetimi (Cookie Authentication) ve arayüz dosyalarını (wwwroot) barındırır.

## 🌟 Sistem Özellikleri
### 🔑 Yetkilendirme & Giriş
- **Rol Tabanlı Kimlik Doğrulama (Role-Based Cookie Authentication):** Admin ve Hasta rolleri için sayfalar ve erişimler tamamen ayrıştırılmıştır.
- **Veritabanı Tohumlama (Seed Data):** Veritabanı ilk kez oluşturulduğunda sistem otomatik olarak örnek departmanları, bir adet yönetici hesabını (`admin` / `123`) ve bir adet hekim hesabını (`doktor` / `123`) kaydeder.

### 👤 Yönetici (Admin) Paneli Özellikleri
- **Dashboard:** Toplam departman, hekim, hasta ve randevu sayılarını gösteren dinamik istatistik kartları. Günlük randevu durumu grafiksel/sayısal analizi.
- **Departman Yönetimi:** Aktif/Pasif departman ekleme, listeleme ve durum güncelleme.
- **Hekim Yönetimi:** Yeni hekim hesabı oluşturma, departmana atama ve hekim bilgilerini yönetme.
- **Hasta Yönetimi:** Sisteme kayıtlı hastaların listelenmesi.
- **Raporlama Modülü:** Tüm randevuları filtreleme (hekim adı, hasta adı, randevu durumu) ve arama sonuçlarını **Excel** veya **PDF** olarak indirme.

### 🏥 Hasta (Patient) Paneli Özellikleri
- **Kayıt & Giriş:** Hastalar kimlik numaraları, e-posta ve iletişim bilgileriyle sisteme üye olabilir.
- **Hekim & Bölüm Listeleme:** Hastanede görev yapan aktif hekimleri ve aktif branşları inceleme.
- **Randevu Alma:** İstedikleri hekim ve tarihe not ekleyerek randevu talebi oluşturma.
- **Randevu Takibi:** Geçmiş ve aktif randevularını görüntüleyebilme, yaklaşan randevuları iptal edebilme.

## 🚀 Kurulum ve Çalıştırma

### 1. Gereksinimler
- .NET 10.0 SDK
- MS SQL Server & SSMS

### 2. Veritabanı Bağlantısı (Connection String)
Güvenlik nedeniyle veritabanı bağlantı adresi gizlenmiştir. Projeyi çalıştırmadan önce:
- [HastaneYonetimiNTier.UI/appsettings.json](file:///c:/Users/Rana/Desktop/SoftITO/.net/HastaneProjesi/HastaneYonetimiNTier.UI/appsettings.json) dosyasını açın.
- `ConnectionStrings:Default` altındaki `YOUR_SERVER_NAME` değerini kendi SQL Server sunucu adınız ile değiştirin:
  ```json
  "ConnectionStrings": {
    "Default": "Server=YOUR_SERVER_NAME;Database=HYS;Trusted_Connection=True;TrustServerCertificate=True;"
  }
  ```

### 3. Veritabanı Oluşturma (Migration)
Terminal/Command Prompt açarak projenin ana dizinine gidin ve aşağıdaki komutu çalıştırarak veritabanı tablolarını oluşturun:
```bash
dotnet ef database update --project HastaneYonetimiNTier.Data --startup-project HastaneYonetimiNTier.UI
```

### 4. Projeyi Çalıştırma
`HastaneYonetimiNTier.UI` dizinine gidip uygulamayı başlatın:
```bash
cd HastaneYonetimiNTier.UI
dotnet run
```
Tarayıcınızda açılan adresten sisteme giriş yapabilirsiniz.
- **Yönetici Girişi:** Kullanıcı Adı: `admin` | Şifre: `123`
- **Hekim Girişi:** Kullanıcı Adı: `doktor` | Şifre: `123`

---

# 🇬🇧 English

## 📝 About The Project
This project was developed as the **3rd project** as part of the **SoftITO Backend Developer Academy** training. Designed under N-Tier (Multi-Layered) architectural guidelines, this system enables digital management of departments, doctors, patients, and appointment schedules.

## 🛠️ Technologies Used
- **Framework:** ASP.NET Core 10.0 MVC
- **Database Access:** Entity Framework Core 10.0 (Code First)
- **Database:** Microsoft SQL Server
- **Reporting & File Export:** 
  - `ClosedXML` (Data export to Excel)
  - `PdfSharpCore` (PDF appointment report generation)
- **UI:** Bootstrap 5, HTML5, CSS3, JavaScript

## 🏗️ Architecture Layers
- **HastaneYonetimiNTier.Model:** Database models, View Models, and system enums (like appointment status).
- **HastaneYonetimiNTier.Data:** DbContext class, DB mapping configurations (Fluent API), and EF Core Migrations files.
- **HastaneYonetimiNTier.UI:** Presentation layer. Houses MVC Controllers, Razor Views, login/authentication cookie handlers, and static web assets (wwwroot).

## 🌟 System Features
### 🔑 Authentication & Login
- **Role-Based Cookie Authentication:** Complete isolation of dashboard portals and route rights for Admin and Patient roles.
- **Automatic Database Seeding:** Upon the first launch, the application automatically registers default seed data including specialties, an admin user (`admin` / `123`), and a doctor user (`doktor` / `123`).

### 👤 Admin Panel Features
- **Statistics Dashboard:** Quick overview metrics showing total departments, doctors, patients, and scheduled visits. Daily booking activity breakdown.
- **Department Management:** List, add, and change active status of medical departments.
- **Doctor Management:** Create new doctor accounts, assign them to a specialty, and toggle active status.
- **Patient Directory:** View all registered system patients.
- **Reporting Tools:** Advanced lookup and filtering of bookings. Allows exporting search results to **Excel** (ClosedXML) or **PDF** (PdfSharpCore).

### 🏥 Patient Panel Features
- **Register & Sign In:** Patients can sign up using their national ID, email, and credentials.
- **Doctor & Specialty Directory:** View list of active departments and active doctors.
- **Book Appointment:** Schedule new doctor visits with customizable date/time and description notes.
- **Appointment History:** Track current or previous appointments, and cancel any upcoming schedule.

## 🚀 Setup & Run

### 1. Prerequisites
- .NET 10.0 SDK
- MS SQL Server & SSMS

### 2. Configure Database Connection
To secure developer credentials, the connection string contains placeholder values. Before running:
- Open [HastaneYonetimiNTier.UI/appsettings.json](file:///c:/Users/Rana/Desktop/SoftITO/.net/HastaneProjesi/HastaneYonetimiNTier.UI/appsettings.json).
- Replace `YOUR_SERVER_NAME` inside `ConnectionStrings:Default` with your local SQL Server instance name:
  ```json
  "ConnectionStrings": {
    "Default": "Server=YOUR_SERVER_NAME;Database=HYS;Trusted_Connection=True;TrustServerCertificate=True;"
  }
  ```

### 3. Database Migration
Open your terminal at the root directory of the repository and execute the following command to build the schema:
```bash
dotnet ef database update --project HastaneYonetimiNTier.Data --startup-project HastaneYonetimiNTier.UI
```

### 4. Run the App
Navigate to the UI project and start the dev server:
```bash
cd HastaneYonetimiNTier.UI
dotnet run
```
Access the URL shown in your terminal.
- **Admin Access:** Username: `admin` | Password: `123`
- **Doctor Access:** Username: `doktor` | Password: `123`
