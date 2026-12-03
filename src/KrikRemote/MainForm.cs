namespace KrikRemote;

public sealed class MainForm : Form
{
    private readonly CheckBox _consent = new()
    {
        Text = "I have read the scope below and approve starting this visible local demo.",
        AutoSize = true,
        MaximumSize = new Size(560, 0),
        Location = new Point(24, 150)
    };

    private readonly Label _status = new()
    {
        Text = "Status: not connected",
        AutoSize = true,
        Location = new Point(24, 195),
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

    private readonly ListBox _activity = new()
    {
        Location = new Point(24, 285),
        Size = new Size(560, 125),
        HorizontalScrollbar = true
    };

    public MainForm()
    {
        Text = "KRIK-Remote — Consent Demo";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(640, 500);
        Size = new Size(660, 500);

        var heading = new Label
        {
            Text = "KRIK-Remote",
            AutoSize = true,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            Location = new Point(24, 22)
        };
        var explanation = new Label
        {
            Text = "Transparent remote-support prototype. This build is local-only: it does not connect to another computer, capture input, run commands, or transfer files.",
            AutoSize = false,
            Size = new Size(560, 55),
            Location = new Point(24, 65)
        };
        var scope = new Label
        {
            Text = "Demo scope: show consent, display session status, record local demo events, and allow immediate session termination.",
            AutoSize = false,
            Size = new Size(560, 45),
            Location = new Point(24, 110)
        };

        Controls.AddRange([heading, explanation, scope, _consent, _status, _start, _end, _activity]);
        _consent.CheckedChanged += (_, _) => HandleConsentChanged();
        _start.Click += (_, _) => StartDemoSession();
        _end.Click += (_, _) => EndDemoSession("Local demo session ended by user.");
        FormClosing += (_, _) =>
        {
            if (_end.Enabled)
                EndDemoSession("Application closed; demo session ended.");
        };

        AddActivity("Application opened.");
    }

    private void AddActivity(string message)
    {
        _activity.Items.Add($"{DateTime.Now:HH:mm:ss}  {message}");
        _activity.TopIndex = _activity.Items.Count - 1;
    }

    private void HandleConsentChanged()
    {
        if (!_consent.Checked)
        {
            _start.Enabled = false;

            if (_end.Enabled)
                EndDemoSession("Consent withdrawn; demo session ended immediately.");

            return;
        }

        _start.Enabled = !_end.Enabled;
    }

    private void StartDemoSession()
    {
        if (!_consent.Checked || _end.Enabled) return;

        _status.Text = "● DEMO SESSION ACTIVE — local UI only";
        _status.ForeColor = Color.DarkGreen;
        _start.Enabled = false;
        _end.Enabled = true;
        AddActivity("Local demo session started with user consent.");
    }

    private void EndDemoSession(string reason)
    {
        if (!_end.Enabled) return;

        _status.Text = "Status: not connected";
        _status.ForeColor = SystemColors.ControlText;
        _start.Enabled = _consent.Checked;
        _end.Enabled = false;
        AddActivity(reason);
    }
}
