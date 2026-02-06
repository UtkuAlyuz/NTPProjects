using System;
using System.Speech.Synthesis;
using System.Collections.Generic;

namespace SesliAsistan
{
    class Program
    {
        static SpeechSynthesizer synthesizer = new SpeechSynthesizer();

        static Dictionary<string, string> komutlar = new Dictionary<string, string>()
        {
            { "saat", "Şu anki saat: " },
            { "tarih", "Bugünün tarihi: " },
            { "merhaba", "Merhaba! Size nasıl yardımcı olabilirim?" },
            { "nasılsın", "Ben bir yapay zeka asistanıyım, her zaman iyiyim!" },
            { "hesapla", "Hesaplama yapmak için 'hesapla 5+3' yazın" },
            { "yardım", "Komutlar: saat, tarih, merhaba, nasılsın, hesapla, çıkış" }
        };

        static void Main(string[] args)
        {
            Console.WriteLine("=== Sesli Asistan ===");
            Console.WriteLine("Türkçe Sesli Asistan'a hoş geldiniz!");
            Console.WriteLine("Komutlarınızı yazın, sesli yanıt alacaksınız.\n");
            Console.WriteLine("Komutlar: saat, tarih, merhaba, nasılsın, hesapla, yardım");
            Console.WriteLine("Çıkmak için 'çıkış' yazın\n");

            // Türkçe ses ayarı (mevcut değilse İngilizce kullanılır)
            try
            {
                synthesizer.SelectVoiceByHints(VoiceGender.Female, VoiceAge.Adult);
                synthesizer.Rate = 0; // Normal hız
                synthesizer.Volume = 100; // Maksimum ses
            }
            catch { }

            Konusma("Merhaba! Ben sizin sesli asistanınızım. Size nasıl yardımcı olabilirim?");

            while (true)
            {
                Console.Write("\nSiz: ");
                string girdi = Console.ReadLine()?.ToLower();

                if (girdi == "çıkış" || girdi == "cikis" || girdi == "q")
                {
                    Konusma("Hoşçakalın! İyi günler dilerim.");
                    break;
                }

                string yanit = KomutIsle(girdi);
                Console.WriteLine($"Asistan: {yanit}");
                Konusma(yanit);
            }

            synthesizer.Dispose();
        }

        static string KomutIsle(string komut)
        {
            if (komut.Contains("saat"))
            {
                return $"Şu anki saat: {DateTime.Now:HH:mm}";
            }
            else if (komut.Contains("tarih"))
            {
                return $"Bugünün tarihi: {DateTime.Now:dd MMMM yyyy, dddd}";
            }
            else if (komut.Contains("hesapla"))
            {
                try
                {
                    // Basit hesaplama
                    string ifade = komut.Replace("hesapla", "").Trim();
                    
                    if (ifade.Contains("+"))
                    {
                        var parcalar = ifade.Split('+');
                        double sonuc = double.Parse(parcalar[0]) + double.Parse(parcalar[1]);
                        return $"Sonuç: {sonuc}";
                    }
                    else if (ifade.Contains("-"))
                    {
                        var parcalar = ifade.Split('-');
                        double sonuc = double.Parse(parcalar[0]) - double.Parse(parcalar[1]);
                        return $"Sonuç: {sonuc}";
                    }
                    else if (ifade.Contains("*"))
                    {
                        var parcalar = ifade.Split('*');
                        double sonuc = double.Parse(parcalar[0]) * double.Parse(parcalar[1]);
                        return $"Sonuç: {sonuc}";
                    }
                    else if (ifade.Contains("/"))
                    {
                        var parcalar = ifade.Split('/');
                        double sonuc = double.Parse(parcalar[0]) / double.Parse(parcalar[1]);
                        return $"Sonuç: {sonuc}";
                    }
                    return "Hesaplama için örnek: hesapla 5+3";
                }
                catch
                {
                    return "Hesaplama yapılamadı. Örnek: hesapla 5+3";
                }
            }

            // Komutları kontrol et
            foreach (var anahtar in komutlar.Keys)
            {
                if (komut.Contains(anahtar))
                {
                    return komutlar[anahtar];
                }
            }

            return "Üzgünüm, bu komutu anlamadım. 'yardım' yazarak komutları görebilirsiniz.";
        }

        static void Konusma(string metin)
        {
            try
            {
                synthesizer.SpeakAsync(metin);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ses sentezi hatası: {ex.Message}");
            }
        }
    }
}
