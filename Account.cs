namespace CarRentalManagement.Data;

/// <summary>The three kinds of people who can sign in.</summary>
internal enum UserRole { SuperAdmin, Admin, Customer }

/// <summary>One row of the Users table: the people who log in.</summary>
internal sealed class Account
{
    public Account(int id, string name, string email, string mobile, UserRole role, string password, bool active = true)
    {
        Id = id;
        Name = name;
        Email = email;
        Mobile = mobile;
        Role = role;
        Password = password;
        Active = active;
    }

    public int Id { get; }
    public string Name { get; }
    public string Email { get; }
    public string Mobile { get; }
    public UserRole Role { get; }
    public string Password { get; }
    public bool Active { get; }

    public string RoleLabel => Role switch
    {
        UserRole.SuperAdmin => "Super Admin",
        UserRole.Admin => "Admin",
        _ => "Customer"
    };

    public string Initials
    {
        get
        {
            var parts = Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "?";
            return parts.Length == 1
                ? parts[0][..1].ToUpperInvariant()
                : string.Concat(parts[0][..1], parts[^1][..1]).ToUpperInvariant();
        }
    }

    public string LoginId =>
        string.IsNullOrWhiteSpace(Mobile) ? Email : $"{Email} · {Mobile}";
}
