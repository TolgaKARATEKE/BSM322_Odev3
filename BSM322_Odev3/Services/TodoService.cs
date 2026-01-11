using Newtonsoft.Json;

namespace BSM322_Odev3.Services
{
    public class TodoItem
    {
        public string Text { get; set; }
        public bool IsDone { get; set; }
    }

    public class TodoService
    {
        // Dosyayı telefonun uygulama için ayırdığı özel klasöre kaydediyorum.
        private string _filePath = Path.Combine(FileSystem.AppDataDirectory, "todo_list.json");

        public async Task SaveTodosAsync(List<TodoItem> todos)
        {
            // Listeyi JSON formatına çevirip dosyaya yazıyoruz.
            var json = JsonConvert.SerializeObject(todos);
            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<List<TodoItem>> LoadTodosAsync()
        {
            // Dosya yoksa hata vermesin, boş liste dönsün.
            if (!File.Exists(_filePath)) return new List<TodoItem>();

            // Dosyayı okuyup tekrar listeye çeviriyoruz.
            var json = await File.ReadAllTextAsync(_filePath);
            return JsonConvert.DeserializeObject<List<TodoItem>>(json) ?? new List<TodoItem>();
        }
    }
}