# Key Event Logger

**C# · .NET 10 · Windows Forms · Fırat Üniversitesi – YMH 219**

Key Event Logger, Fırat Üniversitesi **YMH 219 – Nesne Tabanlı Programlama** dersi kapsamında geliştirilen bir Windows Forms uygulamasıdır. Uygulama, klavye olaylarının bir masaüstü uygulaması içerisinde yakalanmasını, zaman bilgisiyle kaydedilmesini, listelenmesini ve metin dosyasına aktarılmasını sağlar.

## İçindekiler

- [Proje Hakkında](#proje-hakkında)
- [Özellikler](#özellikler)
- [Kapsam ve Gizlilik](#kapsam-ve-gizlilik)
- [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
- [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma)
- [Kullanım](#kullanım)
- [Proje Yapısı](#proje-yapısı)
- [Temel Bileşenler](#temel-bileşenler)
- [Uygulanan OOP Konuları](#uygulanan-oop-konuları)
- [Ders Bilgisi](#ders-bilgisi)

## Proje Hakkında

Uygulama, kullanıcı tarafından etkinleştirilen kayıt işlemi sırasında uygulama penceresine gelen klavye olaylarını takip eder. Kaydedilen olaylar arayüzde listelenir ve istenildiğinde `.txt` biçiminde dışa aktarılır.

Projenin temel amacı; **Event Handling**, sınıf ve nesne kullanımı, sorumlulukların ayrılması ve dosya işlemleri gibi C# konularını Windows Forms üzerinde uygulamaktır.

## Özellikler

| Özellik | Açıklama |
|---|---|
| **Start** | Klavye olaylarının kaydını başlatır. |
| **Stop** | Devam eden kayıt işlemini durdurur. |
| **Clear** | Görüntülenen ve bellekte tutulan kayıtları temizler. |
| **Save** | Kayıtları kullanıcının seçtiği konuma `.txt` dosyası olarak kaydeder. |
| **Zaman bilgisi** | Her kayıtla birlikte olayın gerçekleştiği zaman bilgisi tutulur. |
| **Durum göstergesi** | Kayıt işleminin aktif veya durmuş olduğunu arayüzde gösterir. |

## Kapsam ve Gizlilik

Bu uygulama **global bir keylogger değildir**. Klavye olayları yalnızca uygulamanın kendi penceresi etkin durumdayken yakalanır. Diğer uygulamalara yazılan metinleri veya sistem genelindeki klavye girişlerini izlemez.

Proje, Windows Forms klavye olaylarını öğrenmek ve test etmek amacıyla hazırlanmıştır.

## Kullanılan Teknolojiler

- **Programlama dili:** C#
- **Platform:** .NET 10 (Windows)
- **Arayüz:** Windows Forms
- **IDE:** Visual Studio 2026
- **Sürüm kontrolü:** Git ve GitHub

## Kurulum ve Çalıştırma

### Gereksinimler

- Windows işletim sistemi
- .NET 10 SDK
- Windows Forms desteği bulunan Visual Studio 2026 veya uyumlu bir sürüm

### Adımlar

1. Depoyu klonlayın:

   ```bash
   git clone https://github.com/yaseminu0/YMH219-KeyEventLogger.git
   ```

2. İndirilen proje klasörünü Visual Studio ile açın.
3. `YMH219_KeyEventLogger.slnx` çözüm dosyasını açın.
4. Gerekli bağımlılıkların yüklenmesini bekleyin.
5. Uygulamayı **F5** tuşuyla veya Visual Studio üzerindeki **Start** seçeneğiyle çalıştırın.

## Kullanım

1. Uygulamayı başlatın.
2. Kayıt işlemini başlatmak için **Start** butonuna tıklayın.
3. Uygulamanın pratik alanına metin girin veya klavye tuşlarına basın.
4. Yakalanan tuş olaylarını ve zaman bilgilerini kayıt listesinden takip edin.
5. Kayıt işlemini bitirmek için **Stop** butonuna tıklayın.
6. Kayıtları dışa aktarmak için **Save** butonuna tıklayın ve dosya konumunu seçin.
7. Yeni bir kayıt listesi oluşturmak için **Clear** butonunu kullanın.

## Proje Yapısı

```text
YMH219-KeyEventLogger/
├── .gitignore
├── YMH219_KeyEventLogger.slnx
└── YMH219_KeyEventLogger/
    ├── App.config
    ├── Form1.cs
    ├── Form1.Designer.cs
    ├── Form1.resx
    ├── Form1.sq-MK.resx
    ├── Program.cs
    ├── Models/
    │   └── KeyLog.cs
    ├── Services/
    │   └── KeyLoggerService.cs
    └── Properties/
        ├── AssemblyInfo.cs
        ├── Resources.Designer.cs
        └── Resources.resx
```

## Temel Bileşenler

- **Form1.cs:** Formun davranışını, kullanıcı etkileşimlerini ve klavye olaylarının arayüze aktarılmasını yönetir.
- **Form1.Designer.cs:** Windows Forms arayüz kontrollerinin tasarım kodunu içerir.
- **Models/KeyLog.cs:** Bir klavye kaydını ve bu kayda ait zaman bilgisini temsil eden model sınıfıdır.
- **Services/KeyLoggerService.cs:** Kayıt durumunu ve kayıt listesiyle ilgili işlemleri yönetir.
- **Program.cs:** Uygulamanın başlangıç noktasını içerir.

## Uygulanan OOP Konuları

Bu projede aşağıdaki programlama konuları kullanılmıştır:

- **Sınıflar ve Nesneler (Classes and Objects)**
- **Olay Yönetimi (Event Handling)**
- **Sorumlulukların Ayrılması (Separation of Responsibilities)**
- **Model ve Servis Yapısı (Model and Service Structure)**
- **Koleksiyonlarla Çalışma (Collections)**
- **Dosya İşlemleri (File I/O)**
- **Windows Forms Kontrolleri ve Diyaloglar (Controls and Dialogs)**

## Ders Bilgisi

- **Ders:** YMH 219 – Nesne Tabanlı Programlama
- **Üniversite:** Fırat Üniversitesi
- **Proje:** Key Event Logger
