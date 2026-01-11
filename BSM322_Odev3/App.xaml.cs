using BSM322_Odev3.Views;

namespace BSM322_Odev3
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Uygulama ilk açıldığında direkt Login sayfasına gitsin istedim.
            // NavigationPage içine koydum ki sayfa geçişleri yapılabilsin.
            MainPage = new NavigationPage(new LoginPage());
        }
    }
}