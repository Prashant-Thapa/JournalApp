using JournalApp.Models;
using JournalApp.Services;

namespace JournalApp.Views;

public partial class JournalPage : ContentPage
{
    private readonly JournalService _service = new();

    public JournalPage() => InitializeComponent();

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var entry = new JournalEntry
        {
            Title = TitleEntry.Text ?? "",
            Content = ContentEditor.Text ?? ""
        };

        if (!_service.SaveEntry(entry))
        {
            await DisplayAlert("Error", "Duplicate entry for today", "OK");
            return;
        }

        await DisplayAlert("Saved", "Journal entry created", "OK");
        await Navigation.PopAsync();
    }
}
