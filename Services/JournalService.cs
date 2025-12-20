using JournalApp.Models;
using JournalApp.Data;

namespace JournalApp.Services;

public class JournalService
{
    private readonly AppDbContext _db = App.Db!;

    public bool Login(string password)
    {
        var user = _db.Users.FirstOrDefault();
        return user != null && user.PasswordHash == password;
    }

    public List<JournalEntry> GetEntries()
        => _db.JournalEntries.OrderByDescending(e => e.CreatedAt).ToList();

    public bool SaveEntry(JournalEntry entry)
    {
        if (_db.JournalEntries.Any(e => e.Title == entry.Title && e.CreatedAt.Date == DateTime.Today))
            return false; // prevent duplicate titles today

        entry.CreatedAt = DateTime.Now;
        _db.JournalEntries.Add(entry);
        _db.SaveChanges();
        return true;
    }

    public void DeleteEntry(JournalEntry entry)
    {
        _db.JournalEntries.Remove(entry);
        _db.SaveChanges();
    }
}
