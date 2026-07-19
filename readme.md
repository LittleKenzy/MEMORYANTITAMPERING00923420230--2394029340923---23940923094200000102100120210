# 🛡️ Memory Anti-Tampering Guard

Aplikasi keamanan memori berbasis C# (Console Application) yang dirancang untuk mendeteksi manipulasi variabel di dalam RAM secara ilegal. Proyek ini mensimulasikan teknik pertahanan sistem terhadap serangan *Memory Injection* atau modifikasi data runtime yang biasa dilakukan menggunakan alat peretas seperti *Cheat Engine*.

## 💡 Cara Kerja (Honey-Pot Variable)
Aplikasi ini menggunakan metode **Shadow Variable (Variabel Bayangan)**:
1. Sistem menyimpan data sensitif pada variabel `SaldoAsli`.
2. Sistem membuat replika data terbalik di memori menggunakan operasi bitwise NOT (`~`) pada variabel `SaldoBayangan`.
3. Selama program berjalan, radar akan terus mencocokkan integritas kedua variabel tersebut. Jika ada peretas yang mengubah nilai `SaldoAsli` langsung di RAM, nilainya tidak akan sinkron lagi dengan `SaldoBayangan`, sehingga sistem otomatis mengunci diri (*Lockdown*).

## 🚀 Fitur Utama
- **In-Memory Integrity Check**: Memantau validitas memori RAM secara realtime setiap 1 detik.
- **Bitwise Complement Verification**: Memanfaatkan operasi bit tingkat rendah untuk menyembunyikan verifikator data asli.
- **Automated Kill-Switch**: Otomatis menghentikan eksekusi program dan memutus simulasi akses database begitu modifikasi ilegal terdeteksi.

## 📸 Tampilan Output Program

### 1. Kondisi Aman (Sistem Bersiaga)
```text
==========================================================
🛡️          ANTI-MEMORY INJECTION MONITORING            🛡️
==========================================================
[INFO] Nilai Saldo saat ini: Rp 500000
Sistem bersiaga memantau integritas memori RAM...
```

### 2. Kondisi Terjadi Serangan (RAM Dimodifikasi)
```text
==========================================================
[🚨 CRITICAL ALERT] SESS_MEMORY_CORRUPTION DETECTED!
[🚨 ALERT] Seseorang mencoba mengubah nilai variabel lewat RAM!
[DATALOG] Nilai Rusak: 9999999 | Harusnya: 500000
[ACTION] Memutus koneksi database & mengunci aplikasi!
==========================================================
```

## 📸 Bukti Eksekusi Proyek

Berikut adalah tampilan visual saat sistem keamanan mendeteksi adanya manipulasi data pada memori RAM:

![Output Anti-Tampering](images/output.png)

## 🛠️ Cara Menguji Fitur Pertahanan
Untuk menguji apakah radar detektor bekerja, kamu tidak perlu menggunakan *Cheat Engine* asli. Cukup lakukan simulasi internal lewat kode:
1. Buka file `Program.cs`.
2. Cari baris berikut di dalam perulangan `while`:
   ```csharp
   // SaldoAsli = 9999999;
   ```
3. Hapus tanda komentar (`//`) agar baris kode tersebut aktif menjadi:
   ```csharp
   SaldoAsli = 9999999;
   ```
4. Jalankan ulang program (`dotnet run`). Sistem akan langsung mendeteksi manipulasi tersebut dan memicu *Critical Alert* berwarna merah.

## ⚖️ Lisensi
Proyek ini dibuat murni untuk tujuan edukasi dan pemahaman dasar mengenai keamanan memori (*Application Memory Security*). Bebas digunakan untuk melengkapi portofolio siber akademis kamu.
