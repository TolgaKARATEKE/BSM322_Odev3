namespace BSM322_Odev3.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();

        // Eðer uygulama zaten karanlýk moddaysa switch açýk gelsin.
        if (Application.Current.UserAppTheme == AppTheme.Dark)
        {
            ThemeSwitch.IsToggled = true;
        }
    }

    private void OnThemeSwitchToggled(object sender, ToggledEventArgs e)
    {
        // Switch'in durumuna göre temayý deðiþtiriyoruz.
        if (e.Value)
        {
            Application.Current.UserAppTheme = AppTheme.Dark;
        }
        else
        {
            Application.Current.UserAppTheme = AppTheme.Light;
        }
    }

    private async void OnClearDataClicked(object sender, EventArgs e)
    {
        // Kullanýcý tüm verileri sýfýrlamak isterse.
        bool answer = await DisplayAlert("Dikkat", "Tüm kayýtlý þehirler ve yapýlacaklar silinsin mi?", "Evet Sil", "Ýptal");

        if (answer)
        {
            // Kayýt dosyalarýnýn yollarýný bulup siliyoruz.
            string weatherPath = Path.Combine(FileSystem.AppDataDirectory, "saved_cities.json");
            string todoPath = Path.Combine(FileSystem.AppDataDirectory, "todo_list.json");

            if (File.Exists(weatherPath)) File.Delete(weatherPath);
            if (File.Exists(todoPath)) File.Delete(todoPath);

            await DisplayAlert("Baþarýlý", "Uygulama verileri temizlendi.", "Tamam");
        }
    }
}