using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Translator
{
    // MyMemory çeviri API'sine bağlanan servis sınıfı.
    // Form, HTTP ve JSON ayrıntılarını bilmeden sadece CevirAsync metodunu çağırır.
    public class CeviriServisi
    {
        public const int MaksimumByte = 500;   // MyMemory tek istekte en fazla 500 bayt kabul ediyor
        private const string ApiAdresi = "https://api.mymemory.translated.net/get";

        // HttpClient her istekte yeniden oluşturulmaz; tek bir örnek paylaşılır
        private static readonly HttpClient _http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        public async Task<string> CevirAsync(string metin, Dil kaynak, Dil hedef)
        {
            // ---- Girdi kontrolleri ----
            metin = metin.Trim();
            if (metin.Length == 0)
                throw new CeviriHatasi("Çevrilecek bir metin yazın.");
            if (kaynak.Kod == hedef.Kod)
                throw new CeviriHatasi("Kaynak ve hedef dil aynı. Farklı bir hedef dil seçin.");
            if (Encoding.UTF8.GetByteCount(metin) > MaksimumByte)
                throw new CeviriHatasi($"Metin çok uzun. Ücretsiz servis tek seferde en fazla {MaksimumByte} bayt kabul ediyor.");

            string adres = $"{ApiAdresi}?q={Uri.EscapeDataString(metin)}&langpair={kaynak.Kod}|{hedef.Kod}";

            // ---- İstek ----
            string json;
            try
            {
                using HttpResponseMessage cevap = await _http.GetAsync(adres);
                if (cevap.StatusCode == HttpStatusCode.TooManyRequests)
                    throw new CeviriHatasi("Servisin günlük ücretsiz çeviri sınırı doldu. Yarın tekrar deneyin.");
                if (!cevap.IsSuccessStatusCode)
                    throw new CeviriHatasi($"Çeviri servisi hata döndürdü (HTTP {(int)cevap.StatusCode}).");

                json = await cevap.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException ex)
            {
                throw new CeviriHatasi("Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new CeviriHatasi("Çeviri servisi zamanında cevap vermedi. Biraz sonra tekrar deneyin.", ex);
            }

            // ---- JSON cevabını çözümleme ----
            return CevabiCozumle(json);
        }

        // Örnek cevap:
        // { "responseData": { "translatedText": "Merhaba dünya", "match": 1 },
        //   "responseStatus": 200, "responseDetails": "", "quotaFinished": false, ... }
        private static string CevabiCozumle(string json)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                JsonElement kok = belge.RootElement;

                // responseStatus bazen sayı (200), bazen metin ("403") olarak geliyor
                int durum = 200;
                if (kok.TryGetProperty("responseStatus", out JsonElement durumEl))
                {
                    if (durumEl.ValueKind == JsonValueKind.Number)
                        durum = durumEl.GetInt32();
                    else if (durumEl.ValueKind == JsonValueKind.String)
                        int.TryParse(durumEl.GetString(), out durum);
                }

                if (kok.TryGetProperty("quotaFinished", out JsonElement kotaEl) && kotaEl.ValueKind == JsonValueKind.True)
                    throw new CeviriHatasi("Servisin günlük ücretsiz çeviri sınırı doldu. Yarın tekrar deneyin.");

                if (durum != 200)
                {
                    string ayrinti = kok.TryGetProperty("responseDetails", out JsonElement d) ? d.ToString() : "";
                    throw new CeviriHatasi("Çeviri servisi isteği kabul etmedi: " + ayrinti);
                }

                string ceviri = kok.GetProperty("responseData").GetProperty("translatedText").GetString() ?? "";

                // Kota dolunca servis bazen uyarıyı çeviri metni gibi gönderiyor
                if (ceviri.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
                    throw new CeviriHatasi("Servisin günlük ücretsiz çeviri sınırı doldu. Yarın tekrar deneyin.");
                if (string.IsNullOrWhiteSpace(ceviri))
                    throw new CeviriHatasi("Servis boş bir çeviri döndürdü.");

                // &#39; gibi HTML karakter kodlarını normal karaktere çevir
                return WebUtility.HtmlDecode(ceviri);
            }
            catch (Exception ex) when (ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException)
            {
                throw new CeviriHatasi("Çeviri servisinden beklenmeyen bir cevap geldi.", ex);
            }
        }
    }
}
