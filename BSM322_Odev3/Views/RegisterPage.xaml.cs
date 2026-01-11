using BSM322_Odev3.Services;

namespace BSM322_Odev3.Views;

public partial class RegisterPage : ContentPage
{
    AuthService _authService = new AuthService();

    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnRegisterButtonClicked(object sender, EventArgs e)
    {
        // Boþ alan býrakmasýnlar.
        if (string.IsNullOrWhiteSpace(RegEmailEntry.Text) || string.IsNullOrWhiteSpace(RegPasswordEntry.Text))
        {
            await DisplayAlert("Hata", "Lütfen bilgileri doldurun.", "Tamam");
            return;
        }

        bool sonuc = await _authService.RegisterAsync(RegEmailEntry.Text, RegPasswordEntry.Text, NameEntry.Text);

        if (sonuc)
        {
            await DisplayAlert("Tebrikler", "Kayýt baþarýyla oluþturuldu! Þimdi giriþ yapabilirsiniz.", "Tamam");
            // Baþarýlý olursa önceki sayfaya (Login) geri dön.
            await Navigation.PopAsync();
        }
        else
        {
            // Firebase genelde þifre kýsa olursa veya email bozuksa hata veriyor.
            await DisplayAlert("Hata", "Kayýt yapýlamadý. Þifre en az 6 karakter olmalý veya email kullanýmda.", "Tamam");
        }
    }
}