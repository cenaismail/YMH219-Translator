namespace Translator
{
    // Bir dili temsil eder: API'ye giden kodu (tr, en...) ve ekranda görünen adı
    public class Dil
    {
        public string Kod { get; }
        public string Ad { get; }

        public Dil(string kod, string ad)
        {
            Kod = kod;
            Ad = ad;
        }

        // ComboBox dili bu metinle gösterir
        public override string ToString() => Ad;

        // Hazır dil listesi
        public static readonly Dil[] Diller =
        {
            new Dil("tr", "Türkçe"),
            new Dil("en", "İngilizce"),
            new Dil("de", "Almanca"),
            new Dil("fr", "Fransızca"),
            new Dil("es", "İspanyolca"),
            new Dil("it", "İtalyanca"),
            new Dil("pt", "Portekizce"),
            new Dil("nl", "Felemenkçe"),
            new Dil("ru", "Rusça"),
            new Dil("ar", "Arapça"),
            new Dil("ja", "Japonca"),
            new Dil("ko", "Korece"),
            new Dil("zh-CN", "Çince"),
        };
    }
}
