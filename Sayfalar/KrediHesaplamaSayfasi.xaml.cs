using System;

namespace BSM322Odev2.Sayfalar
{
    public partial class KrediHesaplamaSayfasi : ContentPage
    {
        public KrediHesaplamaSayfasi()
        {
            InitializeComponent();  // XAML yükleniyor
            labelVade.Text = $"{(int)sliderVade.Value} ay"; // Ýlk vade yazdýrýlýyor
        }

        // Slider deðiþince vade etiketini güncelle
        private void SliderVade_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            labelVade.Text = $"{(int)e.NewValue} ay";
        }

        // Hesapla butonu
        private async void ButtonHesapla_Clicked(object sender, EventArgs e)
        {
            // Girdi doðrulamalarý
            if (pickerKrediTuru.SelectedIndex == -1)
            {
                await DisplayAlert("Hata", "Kredi türünü seçiniz.", "Tamam");
                return;
            }

            if (!decimal.TryParse(entryKrediTutari.Text, out decimal tutar))
            {
                await DisplayAlert("Hata", "Geçerli tutar giriniz.", "Tamam");
                return;
            }

            if (!double.TryParse(entryFaizOrani.Text, out double yillikFaiz))
            {
                await DisplayAlert("Hata", "Faiz oraný hatalý.", "Tamam");
                return;
            }

            int vade = (int)sliderVade.Value;

            // Aylýk faiz oraný
            double r = yillikFaiz / 12 / 100;

            // Aylýk taksit formülü
            double aylikTaksit =
                r == 0 ? (double)tutar / vade :
                (double)tutar * r / (1 - Math.Pow(1 + r, -vade));

            double toplam = aylikTaksit * vade;

            // Sonuçlarý yaz
            labelAylikTaksit.Text = $"{aylikTaksit:N2} TL";
            labelToplamOdeme.Text = $"{toplam:N2} TL";
        }
    }
}
