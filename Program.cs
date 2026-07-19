using System;
using System.Runtime.InteropServices;
using System.Threading;

class MemoryGuard
{
    //variabel asli yang diincar hacker
    static int SaldoAsli = 50000000;

    //variabel bayangan tersembunyi (terkomplementasi/dibalik nilai nya)
    static int SaldoBayangan = ~50000000;

    static void Main()
    {
        Console.Title = "🛡️ MEMORY ANTI-TAMPERING GUARD";
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("==========================================================");
        Console.WriteLine("🛡️          ANTI-MEMORY INJECTION MONITORING            🛡️");
        Console.WriteLine("==========================================================");
        Console.ResetColor();

        Console.WriteLine($"[INFO] Nilai Saldo saat ini: Rp {SaldoAsli}");
        Console.WriteLine("Sistem bersiaga memantau integritas memori RAM...\n");

        while (true)
        {
            // Cek integritas: Apakah nilai asli sinkron dengan nilai bayangan?
            // Tanda ~ digunakan untuk membalikkan bit kembali ke normal
            if (SaldoAsli != ~SaldoBayangan)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("==========================================================");
                Console.WriteLine("[🚨 CRITICAL ALERT] SESS_MEMORY_CORRUPTION DETECTED!");
                Console.WriteLine("[🚨 ALERT] Seseorang mencoba mengubah nilai variabel lewat RAM!");
                Console.WriteLine($"[DATALOG] Nilai Rusak: {SaldoAsli} | Harusnya: {~SaldoBayangan}");
                Console.WriteLine("[ACTION] Memutus koneksi database & mengunci aplikasi!");
                Console.WriteLine("==========================================================");
                Console.ResetColor();
                break; //hentikan program (simulasi lock down)
            }


            // --- JANGAN DIUBAH: Simulasi jika Hacker memodifikasi RAM ---
            // Jika kamu mau mengetes trigger erornya, hapus tanda komentar (//) di bawah ini:
             SaldoAsli = 9999999; 
            // -----------------------------------------------------------

            Thread.Sleep(1000);
        }
        Console.ReadLine();
    }
}