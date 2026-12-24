using CarRentalManagement.Data;

namespace CarRentalManagement.Forms;

/// <summary>
/// The self-service sign-up window. It asks for the same things the login page
/// needs, writes a Customer row into CarRentalDB and hands the new account back
/// so the person goes straight to their dashboard.
/// The labels, boxes and buttons live in RegisterForm.Designer.cs, so they show
/// in Design view and a double-click on a button opens its code.
/// </summary>
public sealed partial class RegisterForm : Form
{
    /// <summary>The account that was just written to the database, null on Cancel.</summary>
    internal Account? NewAccount { get; private set; }

    public RegisterForm()
    {
        InitializeComponent();
        AcceptButton = _save;
        CancelButton = _cancel;
        _name.Focus();
    }

    private void registerSave_Click(object? sender, EventArgs e) => Submit();

    private void registerCancel_Click(object? sender, EventArgs e) => DialogResult = DialogResult.Cancel;

    private void Submit()
    {
        try
        {
            string name = _name.Text.Trim();
            string email = _email.Text.Trim();
            string mobile = _mobile.Text.Trim();
            string password = _password.Text;

            if (name.Length < 3) throw new InvalidOperationException("Please write your full name.");
            if (!email.Contains('@') || !email.Contains('.'))
                throw new InvalidOperationException("Email must look like name@gmail.com.");
            if (mobile.Length < 6) throw new InvalidOperationException("Please write a mobile number.");
            if (password.Length < 5) throw new InvalidOperationException("Password must be at least 5 characters.");
            if (password != _again.Text) throw new InvalidOperationException("The two passwords do not match.");

            NewAccount = Users.Register(name, email, mobile, password);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            _error.Text = Db.DescribeError(ex);
        }
    }
}
