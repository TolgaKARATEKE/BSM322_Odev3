using BSM322_Odev3.Services;

namespace BSM322_Odev3.Views;

public partial class CurrencyPage : ContentPage
{
    // Servis sýnýfýný burada çaðýrýyorum ki metotlarýný kullanabileyim.
    private readonly CurrencyService _service = new CurrencyService();

    public CurrencyPage()
    {
        InitializeComponent();
        // Sayfa ilk oluþtuðunda direkt verileri çekmeye baþlasýn.
        LoadRates();
    }

    private async void LoadRates()
    {
        // Veri gelirken kullanýcý boþ ekran görmesin, dönen yuvarlak çýksýn.
        LoadingIndicator.IsRunning = true;
        RatesList.ItemsSource = null; // Listeyi temizle ki eski verilerle karýþmasýn.

        // Servise gidip güncel kurlarý istiyoruz.
        var rates = await _service.GetRatesAsync();

        // Gelen veriyi ekrandaki listeye baðlýyoruz.
        RatesList.ItemsSource = rates;

        // Ýþlem bitince yükleniyor simgesini durdur.
        LoadingIndicator.IsRunning = false;
    }

    // Sað üstteki yenile butonuna basýnca çalýþýr.
    private void OnRefreshClicked(object sender, EventArgs e)
    {
        LoadRates();
    }
}