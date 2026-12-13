namespace Translator
{
    // Geçmişteki tek bir çeviri. JSON dosyasına kaydedilir.
    public class CeviriKaydi
    {
        public string KaynakDilKodu { get; set; } = "";
        public string HedefDilKodu { get; set; } = "";
        public string KaynakMetin { get; set; } = "";
        public string CeviriMetni { get; set; } = "";
        public DateTime Tarih { get; set; } = DateTime.Now;

        // ListBox'ta görünen satır
        public override string ToString()
        {
            return $"{Tarih:dd.MM HH:mm}   {KaynakDilKodu} → {HedefDilKodu}   {Kisalt(KaynakMetin)}  →  {Kisalt(CeviriMetni)}";
        }

        private static string Kisalt(string metin)
        {
            metin = metin.Replace("\r", " ").Replace("\n", " ").Trim();
            return metin.Length <= 40 ? metin : metin.Substring(0, 40) + "…";
        }
    }
}
