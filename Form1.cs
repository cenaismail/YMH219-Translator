using System.Text;

namespace Translator
{
    public partial class Form1 : Form
    {
        // Üst çubukta hızlı seçim düğmesi olarak görünecek diller
        private static readonly string[] HizliDiller = { "tr", "en", "de", "fr" };

        private readonly CeviriServisi _ceviriServisi = new CeviriServisi();
        private readonly GecmisYoneticisi _gecmis = new GecmisYoneticisi();
        private readonly List<DilDugmesi> _kaynakDugmeleri = new List<DilDugmesi>();
        private readonly List<DilDugmesi> _hedefDugmeleri = new List<DilDugmesi>();

        public Form1()
        {
            InitializeComponent();

            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            btnCevir.Click += async (s, e) => await CevirAsync();
            btnDegistir.Click += (s, e) => DilleriDegistir();
            btnKopyala.Click += (s, e) => Kopyala();
            btnGecmis.Click += (s, e) => GecmisPaneliniAcKapat();
            btnGecmisTemizle.Click += (s, e) => GecmisiTemizle();
            txtKaynak.TextChanged += (s, e) => KarakterSayisiniGuncelle();
            lstGecmis.SelectedIndexChanged += (s, e) => GecmistenGoster();
            cmbKaynak.SelectedIndexChanged += (s, e) => DugmeleriGuncelle();
            cmbHedef.SelectedIndexChanged += (s, e) => DugmeleriGuncelle();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            // Tüm diller açılır listelerde, sık kullanılanlar ayrıca düğme olarak
            cmbKaynak.Items.AddRange(Dil.Diller);
            cmbHedef.Items.AddRange(Dil.Diller);
            HizliDugmeleriOlustur(flpKaynak, cmbKaynak, _kaynakDugmeleri);
            HizliDugmeleriOlustur(flpHedef, cmbHedef, _hedefDugmeleri);

            cmbKaynak.SelectedIndex = 0;   // Türkçe
            cmbHedef.SelectedIndex = 1;    // İngilizce

            string? hata = _gecmis.Yukle();
            GecmisListesiniYenile();
            if (hata != null)
                Durum(hata, Tema.Uyari);

            KarakterSayisiniGuncelle();
            txtKaynak.Focus();
        }

        private void HizliDugmeleriOlustur(FlowLayoutPanel panel, ComboBox liste, List<DilDugmesi> dugmeler)
        {
            foreach (string kod in HizliDiller)
            {
                Dil dil = Dil.Diller.First(d => d.Kod == kod);
                var dugme = new DilDugmesi(dil);
                dugme.Click += (s, e) => liste.SelectedItem = dil;   // seçimi açılır listeye yansıt
                panel.Controls.Add(dugme);
                dugmeler.Add(dugme);
            }
            panel.Controls.SetChildIndex(liste, panel.Controls.Count - 1);   // açılır liste en sağda
        }

        // Seçili dile ait düğmeyi vurgula
        private void DugmeleriGuncelle()
        {
            foreach (DilDugmesi d in _kaynakDugmeleri)
                d.Secili = d.Dil == cmbKaynak.SelectedItem;
            foreach (DilDugmesi d in _hedefDugmeleri)
                d.Secili = d.Dil == cmbHedef.SelectedItem;
        }

        // Ctrl+Enter ile çevir
        private async void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // metin kutusuna yeni satır eklenmesin
                await CevirAsync();
            }
        }

        // ---------------- Çeviri ----------------

        private async Task CevirAsync()
        {
            if (!btnCevir.Enabled) return;   // önceki istek sürüyorsa yenisini başlatma
            if (cmbKaynak.SelectedItem is not Dil kaynak || cmbHedef.SelectedItem is not Dil hedef) return;

            string metin = txtKaynak.Text;

            // İstek sürerken arayüz donmaz; sadece düğme "Çevriliyor…" olur
            IstekModu(true);
            try
            {
                string ceviri = await _ceviriServisi.CevirAsync(metin, kaynak, hedef);

                txtHedef.Text = ceviri;
                lblHedefBilgi.Text = $"{kaynak.Ad} → {hedef.Ad}";
                Durum("Çeviri tamamlandı", Tema.Basarili);

                _gecmis.Ekle(new CeviriKaydi
                {
                    KaynakDilKodu = kaynak.Kod,
                    HedefDilKodu = hedef.Kod,
                    KaynakMetin = metin.Trim(),
                    CeviriMetni = ceviri
                });
                GecmisListesiniYenile();
                string? kayitHatasi = _gecmis.Kaydet();
                if (kayitHatasi != null)
                    Durum(kayitHatasi, Tema.Uyari);
            }
            catch (CeviriHatasi ex)
            {
                // Beklenen hatalar: boş metin, aynı dil, internet yok, kota doldu...
                Durum(ex.Message, Tema.Hata);
                MessageBox.Show(ex.Message, "Çeviri yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                // Beklenmeyen hatalarda da uygulama kapanmasın
                Durum("Beklenmeyen bir hata oluştu", Tema.Hata);
                MessageBox.Show("Beklenmeyen bir hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                IstekModu(false);
            }
        }

        private void IstekModu(bool istekSuruyor)
        {
            btnCevir.Enabled = !istekSuruyor;
            btnCevir.Text = istekSuruyor ? "Çevriliyor…" : "Çevir";
            btnCevir.BackColor = istekSuruyor ? Tema.DugmeArka : Tema.Vurgu;
            btnCevir.ForeColor = istekSuruyor ? Tema.DugmeYazi : Tema.VurguUzerindeYazi;
            if (istekSuruyor)
                Durum("Çeviri servisine istek gönderiliyor…", Tema.SolukYazi);
        }

        // ---------------- Diğer işlemler ----------------

        private void DilleriDegistir()
        {
            object? kaynak = cmbKaynak.SelectedItem;
            cmbKaynak.SelectedItem = cmbHedef.SelectedItem;
            cmbHedef.SelectedItem = kaynak;

            // Çeviri varsa metinleri de yer değiştir
            if (txtHedef.Text.Length > 0)
            {
                string eski = txtKaynak.Text;
                txtKaynak.Text = txtHedef.Text;
                txtHedef.Text = eski;
            }
            lblHedefBilgi.Text = "";
        }

        private void Kopyala()
        {
            if (txtHedef.Text.Length == 0)
            {
                Durum("Kopyalanacak bir çeviri yok", Tema.Uyari);
                return;
            }
            Clipboard.SetText(txtHedef.Text);
            Durum("Çeviri panoya kopyalandı", Tema.Basarili);
        }

        private void KarakterSayisiniGuncelle()
        {
            int bayt = Encoding.UTF8.GetByteCount(txtKaynak.Text.Trim());
            lblKarakter.Text = $"{bayt} / {CeviriServisi.MaksimumByte}";
            lblKarakter.ForeColor = bayt > CeviriServisi.MaksimumByte ? Tema.Hata : Tema.SolukYazi;
        }

        // ---------------- Geçmiş ----------------

        private void GecmisPaneliniAcKapat()
        {
            pnlGecmis.Visible = !pnlGecmis.Visible;
            GecmisDugmesiniGuncelle();
        }

        private void GecmisDugmesiniGuncelle()
        {
            btnGecmis.Text = $"Geçmiş ({_gecmis.Kayitlar.Count}) {(pnlGecmis.Visible ? "▴" : "▾")}";
        }

        private void GecmisListesiniYenile()
        {
            lstGecmis.BeginUpdate();
            lstGecmis.Items.Clear();
            foreach (CeviriKaydi kayit in _gecmis.Kayitlar)
                lstGecmis.Items.Add(kayit);
            lstGecmis.EndUpdate();
            lblGecmisBaslik.Text = "Geçmiş - tekrar görmek için bir satıra tıklayın";
            GecmisDugmesiniGuncelle();
        }

        private void GecmistenGoster()
        {
            if (lstGecmis.SelectedItem is not CeviriKaydi kayit) return;

            Dil? kaynak = Dil.Diller.FirstOrDefault(d => d.Kod == kayit.KaynakDilKodu);
            Dil? hedef = Dil.Diller.FirstOrDefault(d => d.Kod == kayit.HedefDilKodu);
            if (kaynak != null) cmbKaynak.SelectedItem = kaynak;
            if (hedef != null) cmbHedef.SelectedItem = hedef;

            txtKaynak.Text = kayit.KaynakMetin;
            txtHedef.Text = kayit.CeviriMetni;
            lblHedefBilgi.Text = $"Geçmişten · {kayit.Tarih:dd.MM.yyyy HH:mm}";
        }

        private void GecmisiTemizle()
        {
            if (_gecmis.Kayitlar.Count == 0) return;

            var cevap = MessageBox.Show("Tüm çeviri geçmişi silinsin mi?", "Geçmişi temizle",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            _gecmis.Temizle();
            GecmisListesiniYenile();
            string? hata = _gecmis.Kaydet();
            Durum(hata ?? "Geçmiş temizlendi", hata == null ? Tema.Basarili : Tema.Uyari);
        }

        private void Durum(string mesaj, Color renk)
        {
            lblDurum.Text = mesaj;
            lblDurum.ForeColor = renk;
        }
    }
}
