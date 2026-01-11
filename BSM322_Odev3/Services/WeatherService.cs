using Newtonsoft.Json;
using System.Text;

namespace BSM322_Odev3.Services
{
    public class WeatherService
    {
        private string _filePath = Path.Combine(FileSystem.AppDataDirectory, "saved_cities.json");

        public string GetWeatherImageUrl(string cityName)
        {
            // Şehir ismindeki Türkçe karakterleri (ğ, ü, ş vb.) düzeltip linke koyuyoruz.
            // Yoksa MGM sitesi resmi bulamıyor.
            string cleanName = NormalizeCityName(cityName.ToUpper());
            return $"https://www.mgm.gov.tr/sunum/tahmin-klasik-5070.aspx?m={cleanName}&basla=1&bitir=5&rC=111&rZ=fff";
        }

        public async Task SaveCitiesAsync(List<string> cities)
        {
            var json = JsonConvert.SerializeObject(cities);
            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<List<string>> LoadCitiesAsync()
        {
            if (!File.Exists(_filePath))
                return new List<string>();

            var json = await File.ReadAllTextAsync(_filePath);
            return JsonConvert.DeserializeObject<List<string>>(json) ?? new List<string>();
        }

        // Türkçe karakterleri İngilizce karşılıklarına çeviren fonksiyon.
        private string NormalizeCityName(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";

            return text
                .Replace("Ç", "C")
                .Replace("Ğ", "G")
                .Replace("İ", "I")
                .Replace("Ö", "O")
                .Replace("Ş", "S")
                .Replace("Ü", "U")
                .Replace(" ", ""); // Boşlukları da siliyoruz garanti olsun.
        }
    }

    public class CityWeatherItem
    {
        public string CityName { get; set; }
        public string ImageUrl { get; set; }
    }
}