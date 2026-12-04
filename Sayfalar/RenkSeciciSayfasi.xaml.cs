using Microsoft.Maui.Graphics;

namespace BSM322Odev2.Sayfalar
{
    public partial class RenkSeciciSayfasi : ContentPage
    {
        public RenkSeciciSayfasi()
        {
            InitializeComponent();
        }

        // Picker değişince arka plan rengini değiştir
        private void pickerRenk_SelectedIndexChanged(object sender, EventArgs e)
        {
            string secim = pickerRenk.SelectedItem?.ToString();

            // Seçilen renge göre arka planı ayarla
            frameRenk.BackgroundColor = secim switch
            {
                "Kırmızı" => Colors.Red,
                "Yeşil" => Colors.Green,
                "Mavi" => Colors.Blue,
                "Sarı" => Colors.Yellow,
                _ => Colors.LightGray
            };
        }
    }
}
