using JournalApp.Services;

namespace JournalApp.Views;

public partial class LoginPage : ContentPage
{
    private readonly JournalService _service = new();

    public LoginPage() => InitializeComponent();

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (_service.Login(PasswordEntry.Text))
            await Navigation.PushAsync(new DashboardPage());
        else
            await DisplayAlert("Error", "Incorrect password", "OK");
    }
}
