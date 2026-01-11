using BSM322_Odev3.Services;

namespace BSM322_Odev3.Views;

public partial class LoginPage : ContentPage
{
    AuthService _authService;

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // Servisi her seferinde yeniden oluþturmamak için kontrol ediyorum.
        if (_authService == null)
        {
            try
            {
                _authService = new AuthService();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Hata", "Servis hatasý: " + ex.Message, "OK");
                return;
            }
        }

        // Kullanýcý boþ basarsa uyarý verelim.
        if (string.IsNullOrEmpty(EmailEntry.Text) || string.IsNullOrEmpty(PasswordEntry.Text))
        {
            await DisplayAlert("Uyarý", "Email ve þifre giriniz.", "OK");
            return;
        }

        // Servise gidip giriþ yapmayý dene.
        var token = await _authService.LoginAsync(EmailEntry.Text, PasswordEntry.Text);

        if (!string.IsNullOrEmpty(token))
        {
            await DisplayAlert("Baþarýlý", "Giriþ Yapýldý!", "OK");
            // Giriþ baþarýlýysa ana menüye (AppShell) yönlendiriyorum.
            Application.Current.MainPage = new AppShell();
        }
        else
        {
            await DisplayAlert("Hata", "Giriþ baþarýsýz. Kullanýcý yok veya þifre yanlýþ.", "OK");
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        // Kayýt ol butonuna basýnca o sayfaya git.
        await Navigation.PushAsync(new RegisterPage());
    }
}