using JournalApp.Models;
using JournalApp.Services;

namespace JournalApp.Views;

public partial class DashboardPage : ContentPage
{
    private readonly JournalService _service = new();

    public DashboardPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        EntriesList.ItemsSource = _service.GetEntries();
    }

    private async void OnNewEntryClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new JournalPage());
    }

    private void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is JournalEntry entry)
        {
            _service.DeleteEntry(entry);
            EntriesList.ItemsSource = _service.GetEntries(); // refresh list
        }
    }
}
