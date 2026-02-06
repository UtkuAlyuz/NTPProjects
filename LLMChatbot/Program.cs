using System;
using System.Collections.Generic;
using System.Linq;

namespace LLMChatbot
{
    class Program
    {
        // Basit kural tabanlı chatbot
        static Dictionary<string, List<string>> cevaplar = new Dictionary<string, List<string>>()
        {
            { "merhaba", new List<string> { "Merhaba! Nasılsın?", "Selam! Size nasıl yardımcı olabilirim?", "Hey! Hoş geldin!" } },
            { "nasılsın", new List<string> { "İyiyim, teşekkür ederim!", "Harikayım! Sen nasılsın?", "Çok iyiyim, sorduğun için teşekkürler!" } },
            { "ne yapıyorsun", new List<string> { "Seninle sohbet ediyorum!", "Sana yardımcı olmaya çalışıyorum.", "Burada seninle konuşuyorum!" } },
            { "hava", new List<string> { "Hava durumu hakkında bilgim yok, ama umarım güzel havalar vardır!", "Bugün nasıl bir hava var?" } },
            { "teşekkür", new List<string> { "Rica ederim!", "Ne demek, her zaman!", "Yardımcı olabildiysem ne mutlu bana!" } },
            { "hoşçakal", new List<string> { "Görüşmek üzere!", "Hoşçakal, tekrar beklerim!", "Bay bay!" } },
            { "adın ne", new List<string> { "Ben bir chatbot'um, adım ChatBot!", "Bana ChatBot diyebilirsin!", "Ben bir yapay zeka asistanıyım." } },
            { "yardım", new List<string> { "Size nasıl yardımcı olabilirim?", "Ne konuda yardıma ihtiyacın var?", "Buradayım, sorabilirsin!" } }
        };

        static Random random = new Random();

        static void Main(string[] args)
        {
            Console.WriteLine("=== LLM Chatbot (Basit Kural Tabanlı) ===");
            Console.WriteLine("Benimle konuşabilirsiniz. Çıkmak için 'çıkış' yazın.\n");

            while (true)
            {
                Console.Write("Siz: ");
                string girdi = Console.ReadLine()?.ToLower();

                if (girdi == "çıkış" || girdi == "cikis" || girdi == "q")
                {
                    Console.WriteLine("ChatBot: Hoşçakal! Görüşmek üzere!");
                    break;
                }

                string cevap = CevapBul(girdi);
                Console.WriteLine($"ChatBot: {cevap}\n");
            }
        }

        static string CevapBul(string girdi)
        {
            // En uygun cevabı bul
            foreach (var anahtar in cevaplar.Keys)
            {
                if (girdi.Contains(anahtar))
                {
                    var liste = cevaplar[anahtar];
                    return liste[random.Next(liste.Count)];
                }
            }

            // Eğer uygun cevap bulunamazsa
            var varsayilanCevaplar = new List<string>
            {
                "İlginç, bana daha fazla anlat!",
                "Anladım, devam et.",
                "Hmm, bu konuda pek bilgim yok.",
                "Bunu daha önce duymamıştım!",
                "İlginç bir bakış açısı!"
            };

            return varsayilanCevaplar[random.Next(varsayilanCevaplar.Count)];
        }
    }
}
