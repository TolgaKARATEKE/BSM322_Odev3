using BSM322_Odev3.Services;
using System.Collections.ObjectModel;

namespace BSM322_Odev3.Views;

public partial class WeatherPage : ContentPage
{
    WeatherService _service = new WeatherService();
    // ObservableCollection kullanýyorum çünkü listeye eleman ekleyince ekranda otomatik görünsün istiyorum.
    ObservableCollection<CityWeatherItem> _weatherList = new ObservableCollection<CityWeatherItem>();

    List<string> _savedCities = new List<string>();

    public WeatherPage()
    {
        InitializeComponent();
        WeatherList.ItemsSource = _weatherList;

        // Uygulama açýlýnca eski kayýtlý þehirleri geri getir.
        LoadSavedCities();
    }

    private async void LoadSavedCities()
    {
        _savedCities = await _service.LoadCitiesAsync();

        _weatherList.Clear();
        foreach (var city in _savedCities)
        {
            _weatherList.Add(new CityWeatherItem
            {
                CityName = city.ToUpper(),
                // Resim linkini servisten alýyoruz.
                ImageUrl = _service.GetWeatherImageUrl(city)
            });
        }

        UpdateEmptyState();
    }

    private async void OnAddCityClicked(object sender, EventArgs e)
    {
        // Kullanýcýdan þehir ismini almak için küçük bir pencere (Prompt) açýyoruz.
        string result = await DisplayPromptAsync("Þehir Ekle", "Lütfen þehir adýný giriniz (Örn: Ankara):");

        if (!string.IsNullOrWhiteSpace(result))
        {
            string city = result.Trim().ToUpper();

            // Ayný þehri iki kere eklemesin.
            if (_savedCities.Contains(city))
            {
                await DisplayAlert("Uyarý", "Bu þehir zaten listenizde var.", "Tamam");
                return;
            }

            _savedCities.Add(city);

            // Yeni listeyi telefon hafýzasýna kaydediyoruz.
            await _service.SaveCitiesAsync(_savedCities);

            // Ekrana da ekleyelim ki kullanýcý görsün.
            _weatherList.Add(new CityWeatherItem
            {
                CityName = city,
                ImageUrl = _service.GetWeatherImageUrl(city)
            });

            UpdateEmptyState();
        }
    }

    private async void OnDeleteCityClicked(object sender, EventArgs e)
    {
        // Hangi satýrdaki sil butonuna basýldýðýný buluyoruz.
        var button = sender as Button;
        var cityToDelete = button.CommandParameter as string;

        // Yanlýþlýkla silinmesin diye soralým.
        bool answer = await DisplayAlert("Silinsin mi?", $"{cityToDelete} þehri silinsin mi?", "Evet", "Hayýr");
        if (answer)
        {
            _savedCities.Remove(cityToDelete);
            var itemToRemove = _weatherList.FirstOrDefault(x => x.CityName == cityToDelete);
            if (itemToRemove != null) _weatherList.Remove(itemToRemove);

            // Güncel hali tekrar kaydet.
            await _service.SaveCitiesAsync(_savedCities);

            UpdateEmptyState();
        }
    }

    // Liste boþsa "Þehir Ekleyin" yazýsýný göster, deðilse gizle.
    private void UpdateEmptyState()
    {
        EmptyLabel.IsVisible = _weatherList.Count == 0;
    }
}