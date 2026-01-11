using System.Xml.Linq;
using System.Text.RegularExpressions;

namespace BSM322_Odev3.Services
{
    public class NewsService
    {
        public async Task<List<NewsItem>> GetNewsAsync(string categoryUrl)
        {
            List<NewsItem> newsList = new List<NewsItem>();

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // Bazı siteler bot olduğumuzu anlayıp engelliyor, o yüzden tarayıcı taklidi yapıyoruz (User-Agent).
                    client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

                    var xmlString = await client.GetStringAsync(categoryUrl);

                    XDocument doc = XDocument.Parse(xmlString);

                    // RSS içindeki haber öğelerini (item) tek tek geziyoruz.
                    foreach (var item in doc.Descendants("item"))
                    {
                        var newsItem = new NewsItem
                        {
                            Title = item.Element("title")?.Value,
                            // Açıklama kısmında bazen <br> <b> gibi HTML kodları geliyor, onları temizliyoruz.
                            Description = StripHtml(item.Element("description")?.Value),
                            Link = item.Element("link")?.Value,
                            PubDate = item.Element("pubDate")?.Value,
                            // Resim varsa al, yoksa varsayılan resmi koy.
                            ImageUrl = item.Element("enclosure")?.Attribute("url")?.Value ?? "dotnet_bot.png"
                        };

                        newsList.Add(newsItem);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Haberler çekilemedi: " + ex.Message);
            }

            return newsList;
        }

        // HTML etiketlerini temizleyen yardımcı metot (Regex kullandım).
        private string StripHtml(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return Regex.Replace(input, "<.*?>", string.Empty);
        }
    }

    public class NewsItem
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string Link { get; set; }
        public string PubDate { get; set; }
    }
}