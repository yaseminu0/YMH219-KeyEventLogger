# Key Event Logger

Fırat Üniversitesi **YMH 219 – Nesne Tabanlı Programlama** dersi kapsamında C# kullanılarak geliştirilmiş basit bir Windows Forms uygulamasıdır.

Uygulama, Windows Forms içerisinde klavye olaylarının nasıl yakalanabileceğini, zaman bilgisiyle birlikte listelenebileceğini ve bir metin dosyasına kaydedilebileceğini göstermektedir.

## Özellikler

- **Start:** Klavye tuşlarını kaydetmeye başlar.
- **Stop:** Klavye kaydını durdurur.
- **Clear:** Ekrandaki kayıtları ve bellekte tutulan mevcut kayıt listesini temizler.
- **Save:** Kaydedilen tuş bilgilerini bir `.txt` dosyasına aktarır.
- **Zaman bilgisi:** Her tuş kaydı, basıldığı saat bilgisiyle birlikte saklanır.
- **Durum göstergesi:** Kaydın aktif veya durmuş olduğunu gösterir.

## Kapsam ve Gizlilik

Bu proje, klavye olaylarını **yalnızca uygulamanın kendi penceresi aktifken** kaydeder. Sistem genelinde çalışan bir klavye izleme aracı değildir ve diğer uygulamalara girilen bilgileri kaydetmez. Uygulama yalnızca kişisel test ve öğrenme amacıyla kullanılmalıdır.

## Kullanılan Teknolojiler

- C#
- .NET 10 (Windows)
- Windows Forms
- Visual Studio 2026

## Gereksinimler

- Windows işletim sistemi
- Visual Studio 2026 veya uyumlu bir Visual Studio sürümü
- Windows Forms desteğine sahip .NET 10 SDK

## Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza klonlayın:

   ```bash
   git clone https://github.com/yaseminu0/YMH219-KeyEventLogger.git
   ```

2. Proje klasörünü açın.
3. **YMH219_KeyEventLogger.slnx** çözüm dosyasını Visual Studio ile açın.
4. Projenin yüklenmesini ve gerekli bağımlılıkların geri yüklenmesini bekleyin.
5. Uygulamayı **F5** tuşuyla veya Visual Studio'daki **Start** seçeneğiyle çalıştırın.

## Kullanım

1. Uygulamayı çalıştırın.
2. Tuş kaydını başlatmak için **Start** butonuna tıklayın.
3. Uygulamanın pratik alanına yazı yazın.
4. Basılan tuşları ve zaman bilgilerini kayıt listesinde görüntüleyin.
5. Kaydı durdurmak için **Stop** butonuna tıklayın.
6. Kayıtları bir metin dosyasına aktarmak için **Save** butonuna tıklayın ve dosyanın kaydedileceği konumu seçin.
7. Mevcut kayıtları temizlemek için **Clear** butonunu kullanın.

## Proje Yapısı

```text
YMH219-KeyEventLogger/
├── YMH219_KeyEventLogger.slnx
├── .gitignore
└── YMH219_KeyEventLogger/
    ├── Form1.cs
    ├── Form1.Designer.cs
    ├── Form1.resx
    ├── Program.cs
    ├── Models/
    │   └── KeyLog.cs
    ├── Services/
    │   └── KeyLoggerService.cs
    └── Properties/
```

### Temel Bileşenler

- **Form1.cs:** Kullanıcı arayüzünü ve klavye olaylarını yönetir.
- **Models/KeyLog.cs:** Kaydedilen tuş bilgisini ve basılma zamanını temsil eder.
- **Services/KeyLoggerService.cs:** Kayıt durumunu yönetir; kayıtları ekler, temizler ve metin dosyasına kaydeder.

## Öğrenme Hedefleri

Bu proje kapsamında aşağıdaki C# ve Windows Forms konuları uygulanmıştır:

- Olay yönetimi (Event Handling)
- Sınıflar ve nesneler (Classes and Objects)
- Sorumlulukların ayrılması (Separation of Responsibilities)
- Koleksiyonlarla çalışma (Collections)
- Dosya işlemleri (File I/O)
- Windows Forms kontrolleri ve iletişim kutuları (Dialogs)

## Ders Bilgisi

**Ders:** YMH 219 – Nesne Tabanlı Programlama  
**Üniversite:** Fırat Üniversitesi
