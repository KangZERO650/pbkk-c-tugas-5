# StudentManager — Tugas Pertemuan 5 PBKK C (2026)

Aplikasi desktop **Student Management System (`StudentManager`)** berbasis **WPF C# (`.NET 10`)**, pola **MVVM**, **Two-Way Data Binding**, **Panel INFORMASI dinamis**, dan **SQL Server (`StudentDB`)** via `Microsoft.Data.SqlClient` (Docker SQL Server 2022).

- **Nama:** Aminudin Wijaya
- **NRP:** `5025241242`
- **Kelas:** PBKK C - 2026

---

## Struktur Proyek

```text
Result/
├── docker-compose.yml                  # SQL Server 2022 Developer (port 1433)
├── init_studentdb.sql                  # DDL StudentDB.Students + 4 data awal
└── StudentManager/
    ├── StudentManager.csproj
    ├── App.xaml / App.xaml.cs
    ├── MainWindow.xaml / MainWindow.xaml.cs
    ├── Models/
    │   └── Student.cs
    ├── ViewModels/
    │   ├── RelayCommand.cs
    │   └── StudentViewModel.cs
    └── Data/
        └── StudentRepository.cs
```

---

## Cara Menjalankan

### 1. Jalankan SQL Server via Docker Compose
```powershell
docker compose up -d
# Tunggu ~10-15 detik hingga SQL Server siap, lalu jalankan skrip init:
docker exec pbkk-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "Pbkk@2026Strong!" -C -i /docker-entrypoint-initdb.d/init_studentdb.sql
```

### 2. Build & Run Aplikasi WPF
```powershell
cd StudentManager
dotnet restore
dotnet build --configuration Release
dotnet run
```

### 3. Hapus Bersih Container Setelah Selesai
```powershell
docker compose down -v
```
