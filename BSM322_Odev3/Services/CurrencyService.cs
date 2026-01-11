using System.Xml.Linq;

namespace BSM322_Odev3.Services
{
    public class CurrencyService
    {
        // Merkez Bankası'nın günlük kur listesi (XML formatında veriyor).
        private const string TcmbUrl = "https://www.tcmb.gov.tr/kurlar/today.xml";

        public async Task<List<CurrencyItem>> GetRatesAsync()
        {
            List<CurrencyItem> currencies = new List<CurrencyItem>();

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // İnternetten XML verisini string olarak indiriyoruz.
                    var xmlString = await client.GetStringAsync(TcmbUrl);

                    // Gelen string veriyi işlenebilir XML nesnesine çeviriyoruz (Parse işlemi).
                    XDocument doc = XDocument.Parse(xmlString);

                    // XML içindeki her bir <Currency> etiketini geziyoruz.
                    foreach (var element in doc.Descendants("Currency"))
                    {
                        string code = element.Attribute("Kod")?.Value;

                        // Hepsini almaya gerek yok, sadece Dolar ve Euro'yu filtreledim.
                        if (code == "USD" || code == "EUR")
                        {
                            currencies.Add(new CurrencyItem
                            {
                                Code = code,
                                Name = element.Element("Isim")?.Value,     // Türkçe adı
                                Buying = element.Element("ForexBuying")?.Value, // Alış fiyatı
                                Selling = element.Element("ForexSelling")?.Value // Satış fiyatı
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // İnternet koparsa falan uygulama çökmesin, hatayı konsola yazalım yeter.
                System.Diagnostics.Debug.WriteLine("Hata: " + ex.Message);
            }

            return currencies;
        }
    }

    // Listede göstereceğim verilerin modeli.
    public class CurrencyItem
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Buying { get; set; }
        public string Selling { get; set; }
    }
}