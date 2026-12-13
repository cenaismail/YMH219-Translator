using System.ComponentModel;

namespace Translator
{
    // Üst çubuktaki "TR", "EN" gibi hızlı dil seçme düğmesi.
    // Button sınıfından kalıtım alır; seçili olup olmadığına göre rengini kendisi ayarlar.
    public class DilDugmesi : Button
    {
        private bool _secili;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Dil Dil { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Secili
        {
            get => _secili;
            set
            {
                _secili = value;
                BackColor = value ? Tema.Vurgu : Tema.DugmeArka;
                ForeColor = value ? Tema.VurguUzerindeYazi : Tema.DugmeYazi;
                FlatAppearance.MouseOverBackColor = value ? Tema.Vurgu : Tema.DugmeUzerinde;
            }
        }

        public DilDugmesi(Dil dil)
        {
            Dil = dil;
            Text = dil.Kod.Substring(0, 2).ToUpperInvariant();   // "tr" -> "TR"
            Size = new Size(42, 30);
            Margin = new Padding(0, 3, 6, 0);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            Secili = false;
        }
    }
}
