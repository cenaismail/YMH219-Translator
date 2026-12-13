# YMH219-Translator — çevir.

Bir çeviri web servisine (API) bağlanarak kullanıcının yazdığı metni başka bir dile çeviren,
koyu temalı bir Windows Forms uygulaması. Nesne Tabanlı Programlama (YMH 219) dersi kapsamında
`HttpClient` ile web API çağrısı, `async/await` ile asenkron programlama ve JSON cevabını
çözümleme konularını uygulamak için geliştirilmiştir.

## Kullanılan teknolojiler

- C# / .NET 10, Windows Forms
- `System.Net.Http.HttpClient` — web API çağrısı
- `async` / `await` — istek sürerken arayüz donmaz
- `System.Text.Json` — JSON cevabını çözümleme ve geçmişi kaydetme
- **Ek NuGet paketi kullanılmamıştır** (hepsi .NET ile birlikte gelir).

### Kullanılan çeviri servisi

**MyMemory Translation API** — ücretsiz ve **API anahtarı gerektirmez**.

```
GET https://api.mymemory.translated.net/get?q=<metin>&langpair=tr|en
```

Anahtar kullanılmadığı için depoda gizli tutulması gereken bir bilgi yoktur.
Ücretsiz kullanımda tek istekte en fazla 500 bayt metin gönderilebilir ve günlük
yaklaşık 5.000 karakter sınırı vardır.

## Kurulum ve çalıştırma

1. Depoyu klonlayın:
   `git clone https://github.com/cenaismail/YMH219-Translator.git`
2. `Translator.slnx` dosyasını Visual Studio 2022 veya üstü ile açın
   (".NET masaüstü geliştirme" iş yükü yüklü olmalıdır).
3. **F5** ile derleyip çalıştırın. Uygulama **internet bağlantısı** gerektirir.

## Özellikler

- Kaynak ve hedef dil seçimi: **TR / EN / DE / FR** hızlı seçim düğmeleri ve 13 dillik açılır liste
- **⇄** düğmesi ile dilleri (ve metinleri) yer değiştirme
- Asenkron çeviri: istek sürerken düğme "Çevriliyor…" olur, pencere donmaz
- **Ctrl+Enter** kısayolu ile çeviri
- Bayt sayacı (servis sınırı 500 bayt)
- Çeviriyi panoya kopyalama
- **Çeviri geçmişi:** son 100 çeviri listelenir, tıklanınca tekrar gösterilir
- **Geçmişi dosyaya kaydetme:** `%AppData%\YMH219-Translator\gecmis.json`
- Koyu minimal arayüz

### Hata yönetimi

Tüm hatalar `CeviriHatasi` sınıfıyla kullanıcıya anlaşılır bir mesaj olarak gösterilir, uygulama kapanmaz:

- Boş metin, aynı kaynak/hedef dil, 500 bayttan uzun metin
- İnternet bağlantısı yok / servise ulaşılamıyor (`HttpRequestException`)
- Servis zamanında cevap vermedi (15 saniye zaman aşımı)
- Günlük ücretsiz kota doldu, servis isteği reddetti
- Servisten beklenmeyen / bozuk JSON cevabı
- Geçmiş dosyası bozuksa geçmiş boş başlatılır

## Proje yapısı

| Dosya | Görevi |
|---|---|
| `CeviriServisi.cs` | API'ye asenkron istek atar, JSON cevabını çözümler, hataları `CeviriHatasi`'na çevirir |
| `CeviriHatasi.cs` | `Exception` sınıfından türeyen, kullanıcıya gösterilecek hata sınıfı |
| `Dil.cs` | Dil kodu ve adı; hazır dil listesi |
| `CeviriKaydi.cs` | Geçmişteki tek bir çeviri |
| `GecmisYoneticisi.cs` | Çeviri geçmişini tutar, JSON dosyasına kaydeder / yükler |
| `DilDugmesi.cs` | `Button` sınıfından türeyen, seçiliyken rengini değiştiren hızlı dil düğmesi |
| `Tema.cs` | Koyu tema renkleri |
| `Form1.cs` / `Form1.Designer.cs` | Ana pencere ve kullanıcı etkileşimi |

## Ekran görüntüleri

**Çeviri ve geçmiş listesi**

![Çeviri ve geçmiş](ekran-goruntuleri/ceviri-ve-gecmis.png)

**İnternet bağlantısı yokken** (uygulama kapanmaz, hata mesajı gösterilir)

![İnternet hatası](ekran-goruntuleri/internet-hatasi.png)

## Bilinen sınırlamalar / geliştirme notları

- MyMemory bir "çeviri belleği" servisidir; bazen önceden kaydedilmiş bir çeviriyi döndürür.
  Bu yüzden nadiren yanlış dilde ya da beklenenden farklı bir çeviri gelebilir
  (örneğin Fransızca istenen bir ifadede İngilizce sonuç).
- Ücretsiz kullanımda tek istek 500 bayt ve günlük yaklaşık 5.000 karakterle sınırlıdır.
- Kaynak dil otomatik algılanmaz, kullanıcının seçmesi gerekir.
- İleride yapılabilecekler: çevrilen metni sesli okutma, kaynak dili otomatik algılama,
  geçmişte arama.

## Geliştirici

- **Ad Soyad:** Cena İsmail
- **Öğrenci No:** 250541615

## Geliştirme sürecine dair not

Bu projenin geliştirilmesinde yapay zekâ asistanı (Claude) kullanılmıştır.
Asistan; arayüz tasarım önerileri, kod örnekleri ve hata ayıklama konusunda yardımcı oldu.
Proje kurulumu, test, ekran görüntüleri ve GitHub süreci öğrenci tarafından yürütülmüştür;
kodun tamamı incelenmiş ve açıklanabilir durumdadır.
