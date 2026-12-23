using System.Diagnostics;

namespace MandelbrotScreensaver;

// The dialog Windows opens from Screen Saver Settings → "Settings…".
internal sealed class SettingsForm : Form
{
    private const string RepoUrl = "https://github.com/ZachBovard/MandelbrotScreensaver";

    private readonly ComboBox screens = MakeCombo();
    private readonly ComboBox speed = MakeCombo();
    private readonly ComboBox detail = MakeCombo();
    private readonly ComboBox colors = MakeCombo();
    private readonly ComboBox spot = MakeCombo();

    public SettingsForm(Settings settings)
    {
        Text = Strings.T("Mandelbrot Screensaver Settings");
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = true;
        StartPosition = FormStartPosition.CenterScreen;
        Icon = LoadAppIcon() ?? Icon;   // the app's own icon, not the blank default
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(12);
        Font = SystemFonts.MessageBoxFont ?? Font;

        screens.Items.AddRange(new object[]
        {
            Strings.T("Main monitor only (others go black)"),
            Strings.T("All monitors"),
        });
        speed.Items.AddRange(Presets.Speeds.Select(s => (object)Strings.T(s.Name)).ToArray());
        detail.Items.AddRange(Presets.Details.Select(d => (object)Strings.T(d.Name)).ToArray());
        colors.Items.AddRange(Presets.Palettes.Select(p => (object)Strings.T(p.Name)).ToArray());
        spot.Items.Add(Strings.T("A random spot each time"));
        spot.Items.AddRange(Presets.Spots.Select(s => (object)Strings.T(s.Name)).ToArray());

        var grid = new TableLayoutPanel
        {
            ColumnCount = 2,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill,
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        AddRow(grid, Strings.T("Screens:"), screens);
        AddRow(grid, Strings.T("Zoom speed:"), speed);
        AddRow(grid, Strings.T("Detail:"), detail);
        AddRow(grid, Strings.T("Colors:"), colors);
        AddRow(grid, Strings.T("Zoom into:"), spot);

        var link = new LinkLabel
        {
            Text = "github.com/ZachBovard/MandelbrotScreensaver",
            AutoSize = true,
            Margin = new Padding(3, 12, 3, 3),
        };
        link.LinkClicked += (_, _) =>
            Process.Start(new ProcessStartInfo(RepoUrl) { UseShellExecute = true });

        var ok = new Button { Text = Strings.T("OK"), DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = Strings.T("Cancel"), DialogResult = DialogResult.Cancel, AutoSize = true };
        var defaults = new Button { Text = Strings.T("Defaults"), AutoSize = true };
        defaults.Click += (_, _) => Display(new Settings());

        var buttons = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 12, 0, 0),
        };
        buttons.Controls.AddRange(new Control[] { cancel, ok, defaults });

        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill,
        };
        layout.Controls.Add(grid);
        layout.Controls.Add(link);
        layout.Controls.Add(buttons);

        Controls.Add(layout);

        AcceptButton = ok;
        CancelButton = cancel;

        Display(settings);
    }

    // A dialog started by another program can open behind it; bring it forward.
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        TopMost = true;
        TopMost = false;
        Activate();
    }

    private static Icon? LoadAppIcon()
    {
        try
        {
            return Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        }
        catch
        {
            return null;
        }
    }

    // The choices as they stand in the dialog.
    public Settings Result => new()
    {
        Screens = (ScreenMode)screens.SelectedIndex,
        Speed = speed.SelectedIndex,
        Detail = detail.SelectedIndex,
        Colors = colors.SelectedIndex,
        Spot = spot.SelectedIndex - 1,   // first entry is "random" = -1
    };

    private void Display(Settings settings)
    {
        screens.SelectedIndex = (int)settings.Screens;
        speed.SelectedIndex = settings.Speed;
        detail.SelectedIndex = settings.Detail;
        colors.SelectedIndex = settings.Colors;
        spot.SelectedIndex = settings.Spot + 1;
    }

    private static ComboBox MakeCombo() => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 300,
        Anchor = AnchorStyles.Left | AnchorStyles.Right,
    };

    private static void AddRow(TableLayoutPanel grid, string text, Control control)
    {
        grid.Controls.Add(new Label
        {
            Text = text,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(3, 7, 12, 3),
        });
        grid.Controls.Add(control);
    }
}
