using Microsoft.Maui.Controls;

namespace BSM322Odev2
{
    // partial olmalı ve x:Class ile aynı isim/namespace'e sahip olmalı
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell(); // veya istediğin başlangıç sayfası
        }
    }
}
