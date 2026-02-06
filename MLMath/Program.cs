using System;
using System.Collections.Generic;
using System.Linq;

namespace MLMath
{
    // Basit Lineer Regresyon ile sayı tahmini
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ML Matematik: Basit Lineer Regresyon ===\n");

            // Eğitim verisi: x ve y değerleri (y = 2x + 3 formülüne yakın)
            double[] xData = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            double[] yData = { 5, 7, 9, 11, 13, 15, 17, 19, 21, 23 };

            Console.WriteLine("Eğitim Verisi:");
            for (int i = 0; i < xData.Length; i++)
            {
                Console.WriteLine($"x: {xData[i]}, y: {yData[i]}");
            }

            // Lineer regresyon ile model eğitimi
            var (slope, intercept) = LinearRegression(xData, yData);

            Console.WriteLine($"\nModel Eğitildi!");
            Console.WriteLine($"Denklem: y = {slope:F2}x + {intercept:F2}");
            Console.WriteLine($"\nTahmin modeli hazır!\n");

            // Tahmin yapma
            while (true)
            {
                Console.Write("Tahmin için x değeri girin (çıkmak için 'q'): ");
                string input = Console.ReadLine();

                if (input.ToLower() == "q") break;

                if (double.TryParse(input, out double x))
                {
                    double tahmin = Predict(x, slope, intercept);
                    Console.WriteLine($"Tahmin: x = {x} için y = {tahmin:F2}\n");
                }
                else
                {
                    Console.WriteLine("Geçerli bir sayı girin!\n");
                }
            }

            // Model performansını test et
            Console.WriteLine("\n=== Model Performans Testi ===");
            double toplam = 0;
            for (int i = 0; i < xData.Length; i++)
            {
                double tahmin = Predict(xData[i], slope, intercept);
                double hata = Math.Abs(yData[i] - tahmin);
                toplam += hata;
                Console.WriteLine($"x: {xData[i]}, Gerçek: {yData[i]}, Tahmin: {tahmin:F2}, Hata: {hata:F2}");
            }
            Console.WriteLine($"\nOrtalama Mutlak Hata: {(toplam / xData.Length):F2}");
        }

        // Lineer regresyon: y = mx + b formülündeki m (slope) ve b (intercept) değerlerini bul
        static (double slope, double intercept) LinearRegression(double[] x, double[] y)
        {
            int n = x.Length;
            double sumX = x.Sum();
            double sumY = y.Sum();
            double sumXY = x.Zip(y, (xi, yi) => xi * yi).Sum();
            double sumX2 = x.Sum(xi => xi * xi);

            double slope = (n * sumXY - sumX * sumY) / (n * sumX2 - sumX * sumX);
            double intercept = (sumY - slope * sumX) / n;

            return (slope, intercept);
        }

        // Tahmin fonksiyonu
        static double Predict(double x, double slope, double intercept)
        {
            return slope * x + intercept;
        }
    }
}
