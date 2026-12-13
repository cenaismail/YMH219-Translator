namespace Translator
{
    // Çeviri sırasında kullanıcıya gösterilecek anlaşılır bir hata.
    // Exception sınıfından kalıtım alır.
    public class CeviriHatasi : Exception
    {
        public CeviriHatasi(string mesaj, Exception? icHata = null) : base(mesaj, icHata) { }
    }
}
