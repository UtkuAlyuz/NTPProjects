using System;
using System.Collections.Generic;

namespace CokluDilCeviri
{
    class Program
    {
        // Basit çeviri sözlüğü (İngilizce -> Türkçe, İspanyolca, Fransızca)
        static Dictionary<string, Dictionary<string, string>> sozluk = new Dictionary<string, Dictionary<string, string>>()
        {
            { "hello", new Dictionary<string, string> { {"tr", "merhaba"}, {"es", "hola"}, {"fr", "bonjour"} } },
            { "world", new Dictionary<string, string> { {"tr", "dünya"}, {"es", "mundo"}, {"fr", "monde"} } },
            { "thank you", new Dictionary<string, string> { {"tr", "teşekkür ederim"}, {"es", "gracias"}, {"fr", "merci"} } },
            { "goodbye", new Dictionary<string, string> { {"tr", "hoşçakal"}, {"es", "adiós"}, {"fr", "au revoir"} } },
            { "good morning", new Dictionary<string, string> { {"tr", "günaydın"}, {"es", "buenos días"}, {"fr", "bonjour"} } },
            { "please", new Dictionary<string, string> { {"tr", "lütfen"}, {"es", "por favor"}, {"fr", "s'il vous plaît"} } },
            { "yes", new Dictionary<string, string> { {"tr", "evet"}, {"es", "sí"}, {"fr", "oui"} } },
            { "no", new Dictionary<string, string> { {"tr", "hayır"}, {"es", "no"}, {"fr", "non"} } }
        };

        static void Main(string[] args)
        {
            Console.WriteLine("=== Çoklu Dil Çeviri Uygulaması ===\n");
            Console.WriteLine("Desteklenen diller: Türkçe (tr), İspanyolca (es), Fransızca (fr)");
            Console.WriteLine("Çıkmak için 'q' yazın\n");

            while (true)
            {
                Console.Write("İngilizce kelime/cümle: ");
                string input = Console.ReadLine()?.ToLower();

                if (input == "q") break;

                Console.Write("Hedef dil (tr/es/fr): ");
                string hedefDil = Console.ReadLine()?.ToLower();

                if (sozluk.ContainsKey(input))
                {
                    if (sozluk[input].ContainsKey(hedefDil))
                    {
                        Console.WriteLine($"Çeviri: {sozluk[input][hedefDil]}\n");
                    }
                    else
                    {
                        Console.WriteLine("Geçersiz dil kodu!\n");
                    }
                }
                else
                {
                    Console.WriteLine("Bu kelime/cümle sözlükte bulunamadı!\n");
                }
            }

            Console.WriteLine("Program sonlandırılıyor...");
        }
    }
}
