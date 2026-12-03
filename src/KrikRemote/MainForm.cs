namespace KrikRemote;

public sealed class MainForm : Form
{
    private readonly CheckBox _consent = new()
    {
        Text = "I understand this is a local demo and approve starting a clearly visible demo session.",
        AutoSize = true,
        MaximumSize = new Size(540, 0),
        Location = new Point(24, 115)
    };

    private readonly Label _status = new()
    {
        Text = "Status: not connected",
        AutoSize = true,
        Location = new Point(24, 190),
        Font = new Font(SystemFonts.DefaultFont, FontStyle.Bold)
    };

    private readonly Button _start = new()
    {
        Text = "Start local demo",
        Location = new Point(24, 235),
        AutoSize = true,
        Enabled = false
    };

    private readonly Button _end = new()
    {
        Text = "End session",
        Location = new Point(165, 235),
        AutoSize = true,
        Enabled = false
    };

    public MainForm()
    {
        Text = "KRIK-Remote — Consent Demo";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(620, 380);
        Size = new Size(660, 390);

        var heading = new Label
        {
            Text = "KRIK-Remote",
            AutoSize = true,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            Location = new Point(24, 22)
        };
        var explanation = new Label
        {
            Text = "Transparent remote-support prototype. This build does not connect to another computer, capture input, or transfer files.",
            AutoSize = false,
            Size = new Size(560, 55),
            Location = new Point(24, 65)
        };

        Controls.AddRange([heading, explanation, _consent, _status, _start, _end]);
        _consent.CheckedChanged += (_, _) => _start.Enabled = _consent.Checked;
        _start.Click += (_, _) => StartDemoSession();
        _end.Click += (_, _) => EndDemoSession();
    }

    private void StartDemoSession()
    {
        if (!_consent.Checked) return;
        _status.Text = "● DEMO SESSION ACTIVE — local UI only";
        _status.ForeColor = Color.DarkGreen;
        _start.Enabled = false;
        _end.Enabled = true;
    }

    private void EndDemoSession()
    {
        _status.Text = "Status: not connected";
        _status.ForeColor = SystemColors.ControlText;
        _start.Enabled = _consent.Checked;
        _end.Enabled = false;
    }
}
