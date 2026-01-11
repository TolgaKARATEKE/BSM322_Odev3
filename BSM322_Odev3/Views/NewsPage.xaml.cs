using BSM322_Odev3.Services;

namespace BSM322_Odev3.Views;

public partial class NewsPage : ContentPage
{
    NewsService _service = new NewsService();

    // Kategori isimleri ve RSS linklerini bir sözlükte (Dictionary) tuttum, yönetmesi kolay olsun diye.
    private Dictionary<string, string> _categories = new Dictionary<string, string>
    {
        { "Manþet", "https://www.trthaber.com/manset_articles.rss" },
        { "Son Dakika", "https://www.trthaber.com/sondakika_articles.rss" },
        { "Gündem", "https://www.trthaber.com/gundem_articles.rss" },
        { "Ekonomi", "https://www.trthaber.com/ekonomi_articles.rss" },
        { "Spor", "https://www.trthaber.com/spor_articles.rss" },
        { "Bilim & Teknoloji", "https://www.trthaber.com/bilim_teknoloji_articles.rss" }
    };

    public NewsPage()
    {
        InitializeComponent();

        // Picker'ýn içine kategorileri dolduruyoruz.
        foreach (var categoryName in _categories.Keys)
        {
            CategoryPicker.Items.Add(categoryName);
        }

        // Açýlýr açýlmaz boþ kalmasýn, ilki seçili gelsin.
        CategoryPicker.SelectedIndex = 0;
    }

    // Kullanýcý kategoriyi deðiþtirince burasý çalýþýyor.
    private async void OnCategoryChanged(object sender, EventArgs e)
    {
        if (CategoryPicker.SelectedIndex == -1) return;

        string selectedName = CategoryPicker.Items[CategoryPicker.SelectedIndex];
        string selectedUrl = _categories[selectedName];

        // Seçilen linki yükleme metoduna gönderiyoruz.
        await LoadNews(selectedUrl);
    }

    private async Task LoadNews(string url)
    {
        // Yükleniyor dairesini döndür.
        LoadingIndicator.IsRunning = true;
        NewsList.ItemsSource = null; // Listeyi temizle ki karýþmasýn.

        try
        {
            var news = await _service.GetNewsAsync(url);

            if (news.Count == 0)
                await DisplayAlert("Uyarý", "Haber bulunamadý.", "Tamam");

            NewsList.ItemsSource = news;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", ex.Message, "Tamam");
        }
        finally
        {
            // Ýþlem bitince yükleniyor simgesini kapat.
            LoadingIndicator.IsRunning = false;
        }
    }

    // Habere týklayýnca tarayýcýda açýlmasý için.
    private async void OnNewsTapped(object sender, TappedEventArgs e)
    {
        var url = e.Parameter as string;
        if (!string.IsNullOrEmpty(url))
        {
            await Launcher.OpenAsync(new Uri(url));
        }
    }
}