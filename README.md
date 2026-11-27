# KEY EVENT LOGGER

**Windows Forms tabanlı klavye olaylarını kaydetme ve inceleme uygulaması**  
C# • .NET 10 • Windows Forms • Event Handling

![C Sharp](https://img.shields.io/badge/Language-C%23-68217A?logo=csharp&logoColor=white)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Framework-Windows%20Forms-0078D7)
![Student Project](https://img.shields.io/badge/Status-Student%20Project-6C63FF)

---

## 📌 Proje Hakkında

**Key Event Logger**, Fırat Üniversitesi Yazılım Mühendisliği bölümü **YMH219 – Nesne Tabanlı Programlama** dersi kapsamında C# ve Windows Forms kullanılarak geliştirilen bir masaüstü uygulamasıdır.

Uygulama, kullanıcı kayıt işlemini başlattığında yalnızca kendi penceresine gelen klavye olaylarını yakalar. Kaydedilen tuşlar zaman bilgisiyle listelenebilir ve dosyaya aktarılabilir.

Projenin amacı; C# ile olay yönetimi, sınıf ve nesne kullanımı, servis-model ayrımı ve dosya işlemleri konularını uygulamalı olarak geliştirmektir.

## 🖼️ Uygulama Görseli

<p align="center">
  <img src="Screenshots/key-event-log.png" alt="Key Event Logger uygulamasında kaydedilen klavye olayları" width="800">
</p>

## ✨ Özellikler

| Özellik | Açıklama |
|---|---|
| **Start** | Klavye olaylarının kaydını başlatır. |
| **Stop** | Aktif kayıt işlemini durdurur. |
| **Clear** | Bellekte tutulan kayıtları ve listedeki görünümü temizler. |
| **Save** | Kaydedilen olayları dosyaya aktarır. |
| **Zaman bilgisi** | Her tuş olayıyla birlikte gerçekleşme zamanını saklar. |
| **Durum göstergesi** | Kayıt işleminin aktif veya durmuş olduğunu gösterir. |

## 🔒 Kapsam ve Gizlilik

Bu uygulama **global bir keylogger değildir**. Klavye olayları yalnızca uygulamanın kendi penceresi etkin durumdayken ve kullanıcı kaydı başlattığında yakalanır. Diğer uygulamalardaki yazıları veya sistem genelindeki klavye girişlerini izlemez.

## 🛠️ Kullanılan Teknolojiler

- **Programlama dili:** C#
- **Platform:** .NET 10 (Windows)
- **Arayüz:** Windows Forms
- **IDE:** Visual Studio 2026
- **Sürüm kontrolü:** Git ve GitHub

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler

- Windows işletim sistemi
- .NET 10 SDK
- Windows Forms desteği bulunan Visual Studio 2026 veya uyumlu bir sürüm

### Adımlar

1. Depoyu klonlayın:

   ```bash
   git clone https://github.com/yaseminu0/YMH219-KeyEventLogger.git
   ```

2. Proje klasörünü Visual Studio ile açın.
3. `YMH219_KeyEventLogger.slnx` çözüm dosyasını açın.
4. Gerekli bağımlılıkların yüklenmesini bekleyin.
5. Uygulamayı **F5** tuşuyla çalıştırın.

## 🎮 Kullanım

1. Uygulamayı çalıştırın.
2. **Start** butonuna tıklayarak kaydı başlatın.
3. Uygulama penceresi aktifken klavye tuşlarına basın.
4. Kaydedilen tuşları ve zaman bilgilerini listeden takip edin.
5. **Stop** ile kaydı durdurun.
6. **Save** ile kayıtları dosyaya aktarın.
7. **Clear** ile kayıt listesini temizleyin.

## 📁 Proje Yapısı

```text
YMH219-KeyEventLogger/
├── Screenshots/
│   └── key-event-log.png
├── YMH219_KeyEventLogger/
│   ├── Models/
│   │   └── KeyLog.cs
│   ├── Services/
│   │   └── KeyLoggerService.cs
│   ├── Form1.cs
│   └── Program.cs
├── .gitignore
├── README.md
└── YMH219_KeyEventLogger.slnx
```

## 🧩 Temel Bileşenler

- **Form1.cs:** Form arayüzünü, kullanıcı etkileşimlerini ve klavye olaylarını yönetir.
- **Models/KeyLog.cs:** Tuş adını ve gerçekleşme zamanını temsil eder.
- **Services/KeyLoggerService.cs:** Kayıt durumunu, olay listesini ve dosyaya aktarma işlemlerini yönetir.
- **Program.cs:** Uygulamanın başlangıç noktasıdır.

## 📚 Uygulanan OOP Konuları

- Sınıflar ve Nesneler (Classes and Objects)
- Olay Yönetimi (Event Handling)
- Sorumlulukların Ayrılması (Separation of Responsibilities)
- Model ve Servis Yapısı (Model and Service Structure)
- Koleksiyonlar (Collections)
- Dosya İşlemleri (File I/O)
- Windows Forms Kontrolleri ve Diyaloglar

## 🎓 Ders ve Geliştirici Bilgileri

- **Ders:** YMH219 – Nesne Tabanlı Programlama
- **Üniversite:** Fırat Üniversitesi
- **Bölüm:** Yazılım Mühendisliği
- **Öğrenci:** Yasemin Ubeyd
- **Öğrenci Numarası:** 250541603
