using BSM322_Odev3.Services;
using System.Collections.ObjectModel;

namespace BSM322_Odev3.Views;

public partial class TodoPage : ContentPage
{
    TodoService _service = new TodoService();
    ObservableCollection<TodoItem> _todos = new ObservableCollection<TodoItem>();

    public TodoPage()
    {
        InitializeComponent();
        TodoList.ItemsSource = _todos;

        LoadData();
    }

    private async void LoadData()
    {
        // Kayýtlý görevleri yükle ve listeye at.
        var list = await _service.LoadTodosAsync();
        _todos.Clear();
        foreach (var item in list) _todos.Add(item);
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TaskEntry.Text)) return;

        // Yeni görevi oluþtur, varsayýlan olarak yapýlmadý (false) olsun.
        var newItem = new TodoItem { Text = TaskEntry.Text, IsDone = false };
        _todos.Add(newItem);

        TaskEntry.Text = ""; // Yazý kutusunu temizle.

        // Her deðiþiklikte dosyayý güncelliyoruz.
        await _service.SaveTodosAsync(_todos.ToList());
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var itemToDelete = button.CommandParameter as TodoItem;

        if (itemToDelete != null)
        {
            bool answer = await DisplayAlert("Silinsin mi?", "Bu görev silinsin mi?", "Evet", "Hayýr");
            if (answer)
            {
                _todos.Remove(itemToDelete);
                await _service.SaveTodosAsync(_todos.ToList());
            }
        }
    }

    // Checkbox iþaretlenince durumu güncellemek için.
    private async void OnCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        await _service.SaveTodosAsync(_todos.ToList());
    }
}