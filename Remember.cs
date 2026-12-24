using System.IO;
using System.Text;

namespace CarRentalManagement.Data;

/// <summary>
/// The "Remember me" tick box. When it is on, the id and the password are written to
/// the person's own AppData folder so the login page fills both boxes next time.
/// The file is scrambled with Base64 so it is not readable at a glance, but it is
/// NOT encryption: anyone who opens the file on that computer can read it. Only the
/// password of the last login is kept, and turning the tick off deletes the file.
/// </summary>
internal static class Remember
{
    private static string FilePath
    {
        get
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "OnTheGo");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "last-login.txt");
        }
    }

    /// <summary>Reads what was saved. An empty password means "email only".</summary>
    public static (string Id, string Password) Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return (string.Empty, string.Empty);

            string[] lines = File.ReadAllLines(FilePath);
            string id = lines.Length > 0 ? lines[0].Trim() : string.Empty;
            string password = lines.Length > 1 ? Unscramble(lines[1].Trim()) : string.Empty;
            return (id, password);
        }
        catch
        {
            return (string.Empty, string.Empty);
        }
    }

    /// <summary>Saves the id. An empty password keeps the id only (tick box off).</summary>
    public static void Save(string id, string password)
    {
        try
        {
            string text = (id ?? string.Empty).Trim() + Environment.NewLine +
                          (string.IsNullOrEmpty(password) ? string.Empty : Scramble(password));

            File.WriteAllText(FilePath, text);
        }
        catch
        {
            // remembering is a convenience; never break a login over it
        }
    }

    /// <summary>Forgets everything. Used when the tick box is not ticked.</summary>
    public static void Clear()
    {
        try
        {
            if (File.Exists(FilePath)) File.Delete(FilePath);
        }
        catch
        {
            // nothing to do
        }
    }

    private static string Scramble(string text) =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes(text));

    private static string Unscramble(string text)
    {
        try
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(text));
        }
        catch
        {
            return string.Empty;
        }
    }
}
