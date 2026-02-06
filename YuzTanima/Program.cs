using System;
using System.Collections.Generic;
using System.Linq;

namespace YuzTanima
{
    // Basit yüz tanıma simülasyonu (gerçek görüntü işleme olmadan)
    class Program
    {
        // Kayıtlı yüz veritabanı (simüle edilmiş özellikler)
        static Dictionary<string, double[]> yuzVeritabani = new Dictionary<string, double[]>()
        {
            { "Ahmet", new double[] { 0.85, 0.72, 0.63, 0.91, 0.45 } },
            { "Ayşe", new double[] { 0.23, 0.89, 0.71, 0.34, 0.92 } },
            { "Mehmet", new double[] { 0.67, 0.43, 0.88, 0.55, 0.29 } },
            { "Zeynep", new double[] { 0.41, 0.76, 0.52, 0.83, 0.67 } },
            { "Ali", new double[] { 0.92, 0.31, 0.74, 0.48, 0.85 } }
        };

        static void Main(string[] args)
        {
            Console.WriteLine("=== Yüz Tanıma Simülasyon Sistemi ===\n");
            Console.WriteLine("Bu basit bir yüz tanıma simülasyonudur.");
            Console.WriteLine("Gerçek uygulamada OpenCV veya Face Recognition API kullanılır.\n");

            while (true)
            {
                Console.WriteLine("\n--- MENÜ ---");
                Console.WriteLine("1. Yüz Tanıma Testi");
                Console.WriteLine("2. Yeni Yüz Kaydet");
                Console.WriteLine("3. Kayıtlı Yüzleri Listele");
                Console.WriteLine("4. Çıkış");
                Console.Write("\nSeçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        YuzTanimaTest();
                        break;
                    case "2":
                        YeniYuzKaydet();
                        break;
                    case "3":
                        YuzleriListele();
                        break;
                    case "4":
                        Console.WriteLine("Program sonlandırılıyor...");
                        return;
                    default:
                        Console.WriteLine("Geçersiz seçim!");
                        break;
                }
            }
        }

        static void YuzTanimaTest()
        {
            Console.WriteLine("\n=== Yüz Tanıma Testi ===");
            Console.WriteLine("Rastgele yüz özellikleri oluşturuluyor...");

            Random random = new Random();
            double[] testOzellikleri = new double[5];
            for (int i = 0; i < 5; i++)
            {
                testOzellikleri[i] = random.NextDouble();
            }

            Console.WriteLine($"Test özellikleri: [{string.Join(", ", testOzellikleri.Select(x => x.ToString("F2")))}]");

            // En yakın eşleşmeyi bul
            string enYakinKisi = null;
            double enDusukMesafe = double.MaxValue;

            foreach (var kvp in yuzVeritabani)
            {
                double mesafe = OklidMesafesi(testOzellikleri, kvp.Value);
                Console.WriteLine($"{kvp.Key}: Mesafe = {mesafe:F4}");

                if (mesafe < enDusukMesafe)
                {
                    enDusukMesafe = mesafe;
                    enYakinKisi = kvp.Key;
                }
            }

            Console.WriteLine($"\n*** Sonuç: ");
            if (enDusukMesafe < 0.5)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Yüz tanındı! Kişi: {enYakinKisi} (Güven: {(1 - enDusukMesafe) * 100:F2}%)");
                Console.ResetColor();
            }
            else if (enDusukMesafe < 0.8)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Olası eşleşme: {enYakinKisi} (Güven: {(1 - enDusukMesafe) * 100:F2}%)");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Yüz tanınamadı! Bilinmeyen kişi.");
                Console.ResetColor();
            }
        }

        static void YeniYuzKaydet()
        {
            Console.WriteLine("\n=== Yeni Yüz Kayıt ===");
            Console.Write("Kişi adı: ");
            string ad = Console.ReadLine();

            if (yuzVeritabani.ContainsKey(ad))
            {
                Console.WriteLine("Bu isimde bir kayıt zaten var!");
                return;
            }

            Random random = new Random();
            double[] ozellikler = new double[5];
            for (int i = 0; i < 5; i++)
            {
                ozellikler[i] = random.NextDouble();
            }

            yuzVeritabani[ad] = ozellikler;
            Console.WriteLine($"✓ {ad} başarıyla kaydedildi!");
            Console.WriteLine($"Özellikler: [{string.Join(", ", ozellikler.Select(x => x.ToString("F2")))}]");
        }

        static void YuzleriListele()
        {
            Console.WriteLine("\n=== Kayıtlı Yüzler ===");
            Console.WriteLine($"Toplam {yuzVeritabani.Count} kişi kayıtlı:\n");

            foreach (var kvp in yuzVeritabani)
            {
                Console.WriteLine($"• {kvp.Key}");
                Console.WriteLine($"  Özellikler: [{string.Join(", ", kvp.Value.Select(x => x.ToString("F2")))}]");
            }
        }

        // İki yüz özelliği arasındaki Öklid mesafesini hesapla
        static double OklidMesafesi(double[] a, double[] b)
        {
            double toplam = 0;
            for (int i = 0; i < a.Length; i++)
            {
                toplam += Math.Pow(a[i] - b[i], 2);
            }
            return Math.Sqrt(toplam);
        }
    }
}
