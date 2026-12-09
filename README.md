<div align="center">

# LinguaFlow — Çok Dilli Sözlük ve Çeviri Uygulaması (API)

**MyMemory REST API ile Asenkron Çeviri, Sözlük Eşleşmeleri, Kalıcı Geçmiş ve Sesli Okuma**

`YMH 219 · Nesne Tabanlı Programlama · Utku Efe Gürsoy (250542005)`

[![.NET](https://img.shields.io/badge/.NET-8.0%20LTS-512BD4?style=flat-square)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12-239120?style=flat-square)](#)
[![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4?style=flat-square)](#)
[![API](https://img.shields.io/badge/API-MyMemory%20REST-38BDF8?style=flat-square)](#)

<br>

<img src="docs/screenshot-1.png" alt="LinguaFlow Canlı Asenkron Çeviri ve Sözlük Önerileri" width="820">

</div>

---

## Proje Adı ve Kısa Açıklama
**YMH219-Translator**, Nesne Tabanlı Programlama (`YMH 219`) dersi kapsamında `HttpClient` ve `System.Text.Json` kullanılarak geliştirilmiş; 12 farklı dil arasında asenkron çeviri yapan, sözlük alternatiflerini eşleşme oranıyla listeleyen, geçmişi JSON/TXT olarak saklayabilen ve çevrilen metni seslendirebilen masaüstü uygulamasıdır.

> [!IMPORTANT]
> **API Tercihi ve Çevrimdışı Güvenlik Sınırı:** Projede ücretsiz ve anahtar gerektirmeyen **MyMemory Translation REST API** (`https://api.mymemory.translated.net/get`) tercih edilmiştir; kaynak kod içinde hiçbir API anahtarı gömülü değildir. Çevrimdışı veya sunucuya ulaşılamayan durumlarda uygulama çökmeden kullanıcıya kırmızı durum şeridi üzerinden anlaşılır hata mesajı gösterir.

---

## Sınıf ve Mimari Yapı (OOP)

| Sınıf | Konum | Sorumluluk |
| :--- | :--- | :--- |
| `CeviriServisi` | `Services/CeviriServisi.cs` | `HttpClient` ile asenkron `GET` isteği, `System.Text.Json` çözümleme ve ağ/zaman aşımı hata yönetimi |
| `GecmisServisi` | `Services/GecmisServisi.cs` | Çeviri geçmişini `translation_history.json` olarak saklama ve `.txt` / `.json` dışa aktarma |
| `SesliOkumaServisi` | `Services/SesliOkumaServisi.cs` | Windows SAPI / OneCore ses motoruyla hedef dilde çevrilen metni seslendirme |
| `DilSecenegi` | `Models/DilSecenegi.cs` | 12 varsayılan kaynak/hedef dil tanımı ve ISO kod modeli |
| `CeviriSonucu` & `SozlukOnerisi` | `Models/CeviriSonucu.cs`, `SozlukOnerisi.cs` | Yanıt durumu, gecikme süresi (`ms`) ve sözlük alternatifleri veri modeli |
| `TranslatorControls` | `UI/TranslatorControls.cs` | Koyu stüdyo arayüzü için yuvarlatılmış `LinguaButton` ve `LinguaPanel` kontrolleri |

```mermaid
classDiagram
    class MainForm
    class CeviriServisi {
        +CevirAsync()
        -ParseMyMemoryResponse()
    }
    class GecmisServisi {
        +Yukle()
        +Ekle()
        +Temizle()
        +DosyayaAktar()
    }
    class SesliOkumaServisi {
        +Oku()
        +Durdur()
    }
    class CeviriSonucu {
        +Basarili
        +CevrilenMetin
        +GecikmeMs
        +Oneriler
    }
    class SozlukOnerisi {
        +Segment
        +Ceviri
        +EslesmeOrani
    }

    MainForm --> CeviriServisi
    MainForm --> GecmisServisi
    MainForm --> SesliOkumaServisi
    CeviriServisi ..> CeviriSonucu
    CeviriSonucu *-- SozlukOnerisi
```

---

## Kullanılan Teknoloji ve NuGet Paketleri

| Bileşen | Kullanım |
| :--- | :--- |
| **Dil ve Çatı** | C# 12 / `.NET 8.0` (`net8.0-windows`, Windows Forms) |
| **`System.Net.Http.HttpClient`** | MyMemory API'ye bloklamasız (`async/await`) HTTP istekleri |
| **`System.Text.Json`** | API yanıtının (`responseData`, `matches`) ve geçmiş JSON dosyalarının işlenmesi |
| **Harici NuGet Paketi** | Gerekmiyor (tamamen .NET 8 temel kütüphaneleri + COM `SAPI.SpVoice` ses çıkışı) |

---

## Kurulum ve Çalıştırma Adımları

### Visual Studio 2022+ ile Çalıştırma
1. Depoyu klonlayın: `git clone https://github.com/UtkuEfeGursoy/YMH219-Translator.git`
2. `YMH219-Translator.sln` çözüm dosyasını açıp `F5` ile çalıştırın.

### .NET CLI ile Çalıştırma
```bash
cd YMH219-Translator
dotnet run --project YMH219-Translator/YMH219-Translator.csproj
```

---

## Uygulamanın Temel Özellikleri
- **Asenkron Çeviri (`Ctrl+Enter` / Buton):** İstek sürerken arayüz donmaz; yanıt süresi milisaniye cinsinden durum rozetinde raporlanır.
- **Sözlük & Alternatif Öneriler:** API'den dönen `matches` dizisi benzersizleştirilip eşleşme yüzdesi çubuklarıyla listelenir.
- **Hızlı Dil Çiftleri & Geçmiş Yönetimi:** Sol panelden `TR → EN`, `EN → TR`, `TR → DE` seçilebilir; geçmiş kayıtları tıklanıp geri yüklenebilir ve `.txt` / `.json` olarak dışa aktarılabilir.
- **Sesli Okuma & Çevrimdışı Hata Kontrolü:** Çeviri sonucu tek tıkla seslendirilir; bağlantı yoksa uygulama kapanmadan açıklayıcı hata şeridi gösterilir.

---

## Arayüz Düzeni ve Tasarım Notları
- Sol geçmiş/hızlı dil çubuğu (`#111622`) ve sağ çift metin kartlı çeviri sahnesi (`#0B0F1A`) ile üst menü çubuğu olmadan modern karanlık stüdyo düzeni kurulmuştur.

| Bölge | Renk | Açıklama |
| :--- | :--- | :--- |
| **Ana Sahne & Kartlar** | `#0B0F1A` / `#151C2C` | Kaynak, hedef çeviri ve sözlük öneri kartları |
| **Etkileşim Vurguları** | `#38BDF8` / `#10B981` | Asenkron çeviri butonu (`Sky`) ve başarılı yanıt/sesli okuma (`Emerald`) |
| **Çevrimdışı Uyarı Şeridi** | `#54182A` / `#EF4444` | Ağ/zaman aşımı hatalarında kullanıcıya gösterilen güvenli uyarı bandı |

---

## Ekran Görüntüleri

<table>
  <tr>
    <td align="center"><img src="docs/screenshot-1.png" alt="Canlı TR-EN Asenkron Çeviri ve Sözlük Eşleşmeleri" width="420"><br><sub>Canlı MyMemory API Yanıtı, Sözlük Önerileri ve Geçmiş</sub></td>
    <td align="center"><img src="docs/screenshot-2.png" alt="Çevrimdışı Ağ Hatası Yönetimi" width="420"><br><sub>Çevrimdışı Durumda Güvenli Hata Mesajı Gösterimi</sub></td>
  </tr>
</table>

---

## Bilinen Sınırlamalar / Geliştirme Notları

> [!NOTE]
> Farklı bilgisayarlarda ve Visual Studio 2022+ sürümlerinde uyumluluk sorunu yaşanmaması için uzun süreli destek (LTS) sürümü olan **`.NET 8.0`** hedeflenmiştir; `.NET 8` ve `.NET 10` dâhil daha yeni SDK'larla sorunsuz derlenip çalışır.

- MyMemory ücretsiz API katmanının anonim günlük karakter kotası bulunmaktadır; yoğun testlerde yanıt limitine ulaşılırsa servis katmanı kullanıcıyı HTTP 429 mesajıyla bilgilendirir. Çalışma zamanı geçmiş dosyası (`translation_history.json`) `.gitignore` ile repo dışında tutulur.

---

## Öğrenci Bilgileri

| Bilgi | Değer |
| :--- | :--- |
| **Adı Soyadı** | Utku Efe Gürsoy |
| **Öğrenci Numarası** | `250542005` |
| **Ders** | Nesne Tabanlı Programlama (`YMH 219`) |
