namespace BSM322_Odev3;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
    }

    private void OnLogoutClicked(object sender, EventArgs e)
    {
        // Çıkış yap butonuna basılınca kullanıcıyı direkt Login sayfasına geri şutluyoruz.
        // NavigationPage içine koydum ki sayfa düzeni (üst bar vs.) düzgün gelsin.
        Application.Current.MainPage = new NavigationPage(new Views.LoginPage());
    }
}