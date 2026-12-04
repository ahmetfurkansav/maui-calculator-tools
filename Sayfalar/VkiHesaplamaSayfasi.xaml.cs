namespace BSM322Odev2.Sayfalar
{
    public partial class VkiHesaplamaSayfasi : ContentPage
    {
        public VkiHesaplamaSayfasi()
        {
            InitializeComponent();
            Hesapla(); // İlk hesaplama
        }

        // Slider değişince hesapla
        private void DegerChanged(object sender, ValueChangedEventArgs e)
        {
            Hesapla();
        }

        // VKİ Hesaplama
        private void Hesapla()
        {
            double kilo = sliderKilo.Value;
            double boy = sliderBoy.Value;

            labelKilo.Text = $"{kilo:F0} kg";
            labelBoy.Text = $"{boy:F0} cm";

            double boyM = boy / 100;
            double vki = kilo / (boyM * boyM);

            labelVki.Text = $"{vki:F2}";

            // VKİ kategorisi
            string kategori =
                vki < 18.5 ? "Zayıf" :
                vki < 25 ? "Normal" :
                vki < 30 ? "Fazla Kilolu" :
                "Obez";

            labelKategori.Text = kategori;
        }
    }
}
