using CarRentalManagement.UI;

namespace CarRentalManagement.Forms;

/// <summary>
/// A small dark window that asks for a handful of values at once. Every Add / Edit
/// screen in the program uses it, so there is one place that knows how a form field
/// looks and how the OK button behaves. The title and the Save / Cancel buttons live
/// in FieldForm.Designer.cs; the rows are added for the fields that are asked for.
/// </summary>
public sealed partial class FieldForm : Form
{
    private readonly List<Control> _inputs = new();

    public sealed record Field(string Label, string Value = "", bool Password = false, string[]? Options = null);

    /// <summary>Designer-only constructor: shows the window with two sample fields.</summary>
    public FieldForm() : this("Sample form", "Design view preview", new[]
    {
        new Field("Full name", "Sajib Ayan"),
        new Field("Role", "Admin", Options: new[] { "Admin", "Customer" })
    })
    {
    }

    private FieldForm(string title, string subtitle, Field[] fields)
    {
        InitializeComponent();

        Text = title;
        ClientSize = new Size(470, 116 + fields.Length * 74);

        _title.Text = title;
        _subtitle.Text = subtitle;

        int y = 72;
        foreach (var field in fields)
        {
            Controls.Add(new Label
            {
                Text = field.Label,
                Location = new Point(24, y),
                AutoSize = true,
                ForeColor = Theme.GlassMuted
            });

            Control input;
            if (field.Options is { Length: > 0 })
            {
                var combo = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    BackColor = Theme.Opaque(Theme.FieldFill),
                    ForeColor = Theme.Ink,
                    Font = Font,
                    Location = new Point(24, y + 22),
                    Width = ClientSize.Width - 48
                };
                combo.Items.AddRange(field.Options);
                int index = Array.IndexOf(field.Options, field.Value);
                combo.SelectedIndex = index >= 0 ? index : 0;
                input = combo;
            }
            else
            {
                input = new TextBox
                {
                    Text = field.Value,
                    UseSystemPasswordChar = field.Password,
                    BackColor = Theme.Opaque(Theme.FieldFill),
                    ForeColor = Theme.Ink,
                    BorderStyle = BorderStyle.FixedSingle,
                    Font = Font,
                    Location = new Point(24, y + 22),
                    Width = ClientSize.Width - 48
                };
            }

            Controls.Add(input);
            _inputs.Add(input);
            y += 74;
        }

        int buttonY = ClientSize.Height - 62;
        _ok.Location = new Point(ClientSize.Width - 224, buttonY);
        _cancel.Location = new Point(ClientSize.Width - 120, buttonY);

        AcceptButton = _ok;
        CancelButton = _cancel;
    }

    private void fieldOk_Click(object? sender, EventArgs e) => DialogResult = DialogResult.OK;

    private void fieldCancel_Click(object? sender, EventArgs e) => DialogResult = DialogResult.Cancel;

    /// <summary>Asks for the values; null means the person pressed Cancel.</summary>
    public static string[]? Ask(IWin32Window owner, string title, string subtitle, params Field[] fields)
    {
        using var form = new FieldForm(title, subtitle, fields);
        if (form.ShowDialog(owner) != DialogResult.OK) return null;

        var values = new string[form._inputs.Count];
        for (int i = 0; i < form._inputs.Count; i++)
            values[i] = form._inputs[i] is ComboBox combo ? combo.SelectedItem?.ToString() ?? string.Empty : form._inputs[i].Text.Trim();

        return values;
    }
}
