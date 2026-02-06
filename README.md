# C# Proje Koleksiyonu

Bu repository, çeşitli C# konsol uygulamalarını içermektedir.

## Projeler

### 1. 💬 Chat Uygulaması
Basit konsol tabanlı chat uygulaması. Mesaj geçmişi ve zaman damgası özellikleri içerir.
- Klasör: `ChatUygulamasi/`
- Çalıştırma: `cd ChatUygulamasi && dotnet run`

### 2. 🌍 Çoklu Dil Çeviri
İngilizce kelime ve cümleleri Türkçe, İspanyolca ve Fransızca'ya çeviren uygulama.
- Klasör: `CokluDilCeviri/`
- Çalıştırma: `cd CokluDilCeviri && dotnet run`

### 3. 🤖 LLM Chatbot
Kural tabanlı basit chatbot uygulaması. Doğal dil işleme simülasyonu.
- Klasör: `LLMChatbot/`
- Çalıştırma: `cd LLMChatbot && dotnet run`

### 4. 📊 ML Math
Lineer regresyon ile matematik tahmin uygulaması. Basit makine öğrenmesi örneği.
- Klasör: `MLMath/`
- Çalıştırma: `cd MLMath && dotnet run`

### 5. 💾 RAM İzleme
Sistem RAM kullanımını gerçek zamanlı izleyen uygulama. Bellek yönetimi ve izleme.
- Klasör: `RamTabanli/`
- Çalıştırma: `cd RamTabanli && dotnet run`

### 6. 🎙️ Sesli Asistan
Text-to-Speech özellikli sesli asistan. Saat, tarih ve hesaplama yapabilir.
- Klasör: `SesliAsistan/`
- Çalıştırma: `cd SesliAsistan && dotnet run`

### 7. 👤 Yüz Tanıma Simülasyonu
Yüz tanıma simülasyonu. Öklid mesafesi ile benzerlik hesaplama.
- Klasör: `YuzTanima/`
- Çalıştırma: `cd YuzTanima && dotnet run`

## Gereksinimler

- .NET 6.0 veya üzeri
- Windows işletim sistemi (SesliAsistan ve RamTabanli için)

## Kurulum

Her proje bağımsız çalışır. Bir projeyi çalıştırmak için:

```bash
cd [ProjeKlasoru]
dotnet restore
dotnet run
```

## Tüm Projeleri Test Etme

```powershell
# Her projeyi sırayla derle ve test et
foreach ($dir in Get-ChildItem -Directory) {
    Write-Host "Testing $($dir.Name)..." -ForegroundColor Green
    cd $dir.Name
    dotnet build
    cd ..
}
```

## Lisans

Bu projeler eğitim ve öğrenme amaçlı oluşturulmuştur.

## Geliştirici

Bu projeler basit seviye örneklerdir. Gerçek üretim ortamları için ek güvenlik ve optimizasyon gerekebilir.
