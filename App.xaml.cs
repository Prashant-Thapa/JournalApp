using JournalApp.Data;
using JournalApp.Views;

namespace JournalApp;

public partial class App : Application
{
    public static AppDbContext? Db { get; private set; }

    public App()
    {
        InitializeComponent();

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "journal.db");
        Db = new AppDbContext(dbPath);
        Db.Database.EnsureCreated();

        SeedUser();
    }

    protected override Window CreateWindow(IActivationState? activationState)
        => new Window(new NavigationPage(new LoginPage()));

    private void SeedUser()
    {
        if (!Db!.Users.Any())
        {
            Db.Users.Add(new Models.User
            {
                Username = "admin",
                PasswordHash = "1234"
            });
            Db.SaveChanges();
        }
    }
}
