using Microsoft.Maui.Graphics;

namespace BSM322Odev2.Sayfalar
{
    public partial class RenkSeciciSayfasi : ContentPage
    {
        public RenkSeciciSayfasi()
        {
            InitializeComponent();
        }

        // Picker deðiþince arka plan rengini deðiþtir
        private void pickerRenk_SelectedIndexChanged(object sender, EventArgs e)
        {
            string secim = pickerRenk.SelectedItem?.ToString();

            // Seçilen renge göre arka planý ayarla
            frameRenk.BackgroundColor = secim switch
            {
                "Kýrmýzý" => Colors.Red,
                "Yeþil" => Colors.Green,
                "Mavi" => Colors.Blue,
                "Sarý" => Colors.Yellow,
                _ => Colors.LightGray
            };
        }
    }
}
