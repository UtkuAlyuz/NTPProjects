using System;
using System.Diagnostics;
using System.Threading;

namespace RamTabanli
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== RAM İzleme Uygulaması ===\n");
            Console.WriteLine("RAM kullanımını izlemek için 's' tuşuna basın");
            Console.WriteLine("Çıkmak için 'q' tuşuna basın\n");

            while (true)
            {
                var key = Console.ReadKey(true);

                if (key.KeyChar == 'q' || key.KeyChar == 'Q')
                {
                    Console.WriteLine("\nProgram sonlandırılıyor...");
                    break;
                }
                else if (key.KeyChar == 's' || key.KeyChar == 'S')
                {
                    Console.WriteLine("\n--- RAM İzleme Başlatılıyor (10 saniye) ---");
                    Console.WriteLine("Durdurmak için 'Ctrl+C' tuşlarına basın\n");
                    
                    DateTime baslangic = DateTime.Now;
                    while ((DateTime.Now - baslangic).TotalSeconds < 10)
                    {
                        RamBilgisiGoster();
                        Thread.Sleep(1000);
                    }
                    
                    Console.WriteLine("\n--- İzleme Tamamlandı ---\n");
                }
            }
        }

        static void RamBilgisiGoster()
        {
            Process currentProcess = Process.GetCurrentProcess();
            
            // Sistem toplam RAM bilgisi
            PerformanceCounter ramCounter = new PerformanceCounter("Memory", "Available MBytes");
            float kullanilabilirRam = ramCounter.NextValue();

            // Process RAM kullanımı
            long processRam = currentProcess.WorkingSet64;
            double processRamMB = processRam / (1024.0 * 1024.0);

            // GC heap bilgisi
            long gcMemory = GC.GetTotalMemory(false);
            double gcMemoryMB = gcMemory / (1024.0 * 1024.0);

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] " +
                $"Kullanılabilir RAM: {kullanilabilirRam:F2} MB | " +
                $"Process RAM: {processRamMB:F2} MB | " +
                $"GC Heap: {gcMemoryMB:F2} MB");

            // Bellek durumu uyarısı
            if (kullanilabilirRam < 1000)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  ⚠ UYARI: Düşük bellek!");
                Console.ResetColor();
            }
            else if (kullanilabilirRam < 2000)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  ⚠ DİKKAT: Bellek azalıyor");
                Console.ResetColor();
            }
        }
    }
}
