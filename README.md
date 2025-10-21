# 🚗 CarRentalMvc – ASP.NET MVC + Entity Framework + Identity

**Framework:** ASP.NET MVC (.NET Framework 4.5)  
**ORM:** Entity Framework (Code First)  
**Auth:** ASP.NET Identity (OWIN Cookie)  
**Database:** SQL Server / LocalDB  
**PDF:** iTextSharp  
**Excel:** EPPlus  

---

## ✨ Fitur Utama

| Fitur | Deskripsi |
|-------|------------|
| 🔐 **Login & Register** | Dengan ASP.NET Identity (User & Admin) |
| 🧩 **Role-based Access** | Admin: kelola mobil & laporan, User: sewa mobil |
| 🚙 **CRUD Mobil (Admin)** | Tambah/Edit/Hapus daftar mobil |
| 📅 **Sewa & Pengembalian (User)** | Menghitung total otomatis (harga × hari) |
| 📊 **Laporan PDF & Excel (Admin)** | Export laporan penyewaan dengan iTextSharp & EPPlus |
| 🛡️ **Keamanan** | Hash password, anti-CSRF, anti-XSS, EF parameterized |
| 💾 **Seeder Otomatis** | Membuat role, admin (`admin/Admin@123`), dan contoh mobil |
| 🧱 **EF Migrations Pre-generated** | Folder `Models/Migrations` siap untuk `Update-Database` |

---

## 🧰 Prasyarat
- Windows + Visual Studio 2017 / 2019 / 2022  
- .NET Framework 4.5 atau lebih baru  
- SQL Server (Express / LocalDB)

---

## 🚀 Cara Menjalankan Proyek

1. **Extract ZIP**
   ```
   CarRentalMvc_Project_Final.zip → C:\Projects\CarRentalMvc
   ```

2. **Buka di Visual Studio**
   ```
   File → Open → Project/Solution → pilih CarRentalMvc.sln
   ```

3. **Restore NuGet Packages**
   - Klik kanan solution → “Restore NuGet Packages”
   - Atau lewat console:
     ```
     Update-Package -reinstall
     ```

4. **Periksa Koneksi Database**
   Buka `web.config`:
   ```xml
   <add name="DefaultConnection"
        connectionString="Data Source=(LocalDb)\MSSQLLocalDB;Initial Catalog=CarRentalDb;Integrated Security=True;MultipleActiveResultSets=True"
        providerName="System.Data.SqlClient" />
   ```
   Sesuaikan `Data Source` bila perlu.

5. **Build & Run (F5)**
   - Saat aplikasi start, `DatabaseInitializer.Seed()` akan otomatis membuat:
     - Role: **Admin**, **User**
     - Admin: **admin / Admin@123**
     - Contoh mobil: *Toyota Avanza*, *Honda Jazz*
   - Database & tabel akan dibuat otomatis (EF Code First).

6. **Login**
   - Buka browser: [http://localhost:xxxx](http://localhost:xxxx)
   - Login sebagai **admin/Admin@123**

7. **Opsional – EF Migrations Manual**
   Jika ingin kontrol penuh:
   ```
   Enable-Migrations
   Update-Database
   ```

---

## 📁 Struktur Folder

```
CarRentalMvc/
 ├── App_Start/
 │    ├── RouteConfig.cs
 │    └── IdentityConfig.cs
 ├── Controllers/
 │    ├── AccountController.cs
 │    ├── CarsController.cs
 │    ├── RentalController.cs
 │    ├── ReportsController.cs
 │    └── HomeController.cs
 ├── Models/
 │    ├── Car.cs
 │    ├── Rental.cs
 │    ├── IdentityModels.cs
 │    ├── DatabaseInitializer.cs
 │    └── Migrations/
 │         ├── Configuration.cs
 │         └── InitialMigration.cs
 ├── Views/
 ├── Content/
 │    └── site.css
 ├── sql/
 │    └── CreateDatabase.sql
 ├── CarRentalMvc.sln
 ├── CarRentalMvc.csproj
 └── README.md
```

---

## 🧑‍💻 Akun Default
| Role | Username | Password |
|------|-----------|-----------|
| Admin | `admin` | `Admin@123` |

---

## 🧩 Troubleshooting
| Masalah | Solusi |
|----------|---------|
| ⚠️ **DB tidak terbentuk** | Cek koneksi SQL dan pastikan `DatabaseInitializer.Seed()` berjalan (lihat Output log). |
| ⚠️ **Error Migrations** | Jalankan `Enable-Migrations` → `Update-Database`. |
| ⚠️ **Login gagal** | Pastikan database sudah terisi user `admin`. |
| ⚠️ **PDF/Excel gagal** | Pastikan paket `iTextSharp` & `EPPlus` sudah terinstall. |

---

## 🔐 Catatan Keamanan
- Ganti password default admin segera setelah login pertama.
- Aktifkan SSL untuk deployment production.
- Gunakan hashing & salt lebih kuat bila diperlukan (mis. PBKDF2).

