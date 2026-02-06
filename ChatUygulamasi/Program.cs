using System;
using System.Collections.Generic;

namespace ChatUygulamasi
{
    class Program
    {
        static List<string> mesajlar = new List<string>();

        static void Main(string[] args)
        {
            Console.WriteLine("=== Chat Uygulaması ===");
            Console.WriteLine("Mesaj göndermek için yazın, çıkmak için 'q' yazın\n");

            string kullaniciAdi = "";
            Console.Write("Adınızı girin: ");
            kullaniciAdi = Console.ReadLine();

            while (true)
            {
                Console.Write($"\n{kullaniciAdi}: ");
                string mesaj = Console.ReadLine();

                if (mesaj.ToLower() == "q")
                {
                    Console.WriteLine("Chat sonlandırılıyor...");
                    break;
                }

                if (!string.IsNullOrWhiteSpace(mesaj))
                {
                    string tarih = DateTime.Now.ToString("HH:mm:ss");
                    string tamMesaj = $"[{tarih}] {kullaniciAdi}: {mesaj}";
                    mesajlar.Add(tamMesaj);
                    
                    Console.WriteLine("\n--- Mesaj Geçmişi ---");
                    foreach (var msg in mesajlar)
                    {
                        Console.WriteLine(msg);
                    }
                }
            }
        }
    }
}
