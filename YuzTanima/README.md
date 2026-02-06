# Yüz Tanıma Simülasyonu

Basit yüz tanıma simülasyon uygulaması.

## Çalıştırma
```bash
dotnet run
```

## Özellikler
- Yüz özelliği simülasyonu
- Öklid mesafesi ile benzerlik hesaplama
- Yüz veritabanı yönetimi
- Yeni yüz kaydı
- Yüz tanıma testi
- Güven skoru hesaplama

## Nasıl Çalışır?
Bu uygulama, gerçek görüntü işleme yerine sayısal özellik vektörleri kullanarak
yüz tanıma simülasyonu yapar. Gerçek uygulamalar için:
- OpenCV (Emgu.CV for .NET)
- Face Recognition API
- Azure Face API
- AWS Rekognition
gibi kütüphaneler kullanılabilir.

## Menü
1. Yüz Tanıma Testi - Rastgele yüz tanıma simülasyonu
2. Yeni Yüz Kaydet - Veritabanına yeni kişi ekle
3. Kayıtlı Yüzleri Listele - Tüm kayıtları göster
4. Çıkış
