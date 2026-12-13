using System.Text.Json;

namespace Translator
{
    // Çeviri geçmişini tutar ve JSON dosyasına kaydeder / dosyadan yükler.
    public class GecmisYoneticisi
    {
        private const int MaksimumKayit = 100;

        private List<CeviriKaydi> _kayitlar = new List<CeviriKaydi>();
        private readonly string _dosyaYolu;

        public IReadOnlyList<CeviriKaydi> Kayitlar => _kayitlar;

        public GecmisYoneticisi()
        {
            // C:\Users\<kullanıcı>\AppData\Roaming\YMH219-Translator\gecmis.json
            string klasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-Translator");
            Directory.CreateDirectory(klasor);
            _dosyaYolu = Path.Combine(klasor, "gecmis.json");
        }

        // En yeni kayıt en üstte
        public void Ekle(CeviriKaydi kayit)
        {
            _kayitlar.Insert(0, kayit);
            if (_kayitlar.Count > MaksimumKayit)
                _kayitlar.RemoveAt(_kayitlar.Count - 1);
        }

        public void Temizle()
        {
            _kayitlar.Clear();
        }

        // Başarılıysa null, değilse hata mesajı döndürür
        public string? Kaydet()
        {
            try
            {
                string json = JsonSerializer.Serialize(_kayitlar, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_dosyaYolu, json);
                return null;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return "Çeviri geçmişi kaydedilemedi: " + ex.Message;
            }
        }

        public string? Yukle()
        {
            if (!File.Exists(_dosyaYolu))
                return null;   // ilk çalıştırma, hata değil

            try
            {
                string json = File.ReadAllText(_dosyaYolu);
                _kayitlar = JsonSerializer.Deserialize<List<CeviriKaydi>>(json) ?? new List<CeviriKaydi>();
                return null;
            }
            catch (JsonException)
            {
                _kayitlar = new List<CeviriKaydi>();
                return "Geçmiş dosyası bozuk olduğu için okunamadı; geçmiş boş başlatıldı.";
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                _kayitlar = new List<CeviriKaydi>();
                return "Geçmiş dosyası okunamadı: " + ex.Message;
            }
        }
    }
}
