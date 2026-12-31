# StockEase – Aplikasi Inventaris Berbasis Desktop

Aplikasi desktop Windows Forms (C#) untuk mengelola data produk, stok masuk dan keluar, laporan inventaris, serta pengguna dengan hak akses berbeda untuk admin, owner, dan staf gudang.

Proyek kelompok (4 orang), mata kuliah **Visual Programming**, Universitas Multimedia Nusantara, 2026.

**Video demo:** [youtu.be/X6Wxt78V5N4](https://youtu.be/X6Wxt78V5N4)

## Fitur

- Login dengan tiga peran pengguna: Admin, Owner, dan Staf Gudang, masing-masing dengan menu sesuai hak akses
- Dashboard ringkasan stok, produk dengan stok rendah, dan grafik
- Kelola produk: tambah, ubah, hapus, lihat detail, dan filter
- Mutasi stok masuk dan keluar, termasuk input lewat scan barcode
- Riwayat mutasi stok
- Laporan inventaris, stok rendah, dan mutasi stok (Crystal Reports) yang bisa diekspor
- Manajemen pengguna oleh admin

## Tampilan

![Dashboard](images/dashboard.png)

| Halaman | Screenshot |
|---|---|
| Daftar produk | [daftar-produk.png](images/daftar-produk.png) |
| Mutasi stok | [mutasi-stok.png](images/mutasi-stok.png) |
| Export laporan | [export-laporan.png](images/export-laporan.png) |
| Manajemen user | [manajemen-user.png](images/manajemen-user.png) |

## Diagram

### Use Case Diagram

![Use Case Diagram](images/use-case-diagram.png)

### Class Diagram

![Class Diagram](images/class-diagram.png)

Activity diagram: [login](images/activity-login.png) · [stok masuk](images/activity-stok-masuk.png)

## Teknologi

C# · .NET Framework 4.7.2 · Windows Forms (MDI) · ADO.NET · SQL Server · LINQ · Crystal Reports · Syncfusion · ZXing.Net (barcode)

## Cara menjalankan

1. Buat database di SQL Server Express dengan menjalankan [`database/StockEase.sql`](database/StockEase.sql). Nama database: `StockEase_Part1`.
2. Buka `src/StockEase.sln` di Visual Studio, lalu restore paket NuGet.
3. Isi license key Syncfusion milikmu di `src/Program.cs` (ganti `YOUR_SYNCFUSION_LICENSE_KEY`).
4. Pastikan SAP Crystal Reports runtime untuk Visual Studio sudah terpasang.
5. Jalankan aplikasi. Akun demo: username `admin`, password `123456`.

## Peran saya

Mengerjakan coding MDI Form serta File & Stream, mendesain form, membuat diagram UML, dan merancang database.
