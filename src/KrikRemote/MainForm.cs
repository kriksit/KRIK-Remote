namespace KrikRemote;

public sealed class MainForm : Form
{
    private readonly Label _status = new()
    {
        Text = "Status: not connected",
        AutoSize = true,
        Location = new Point(24, 195),
        Font = new Font(SystemFonts.DefaultFont, FontStyle.Bold)
    };

    private readonly Button _request = new()
    {
        Text = "Request permission",
        Location = new Point(24, 235),
        AutoSize = true
    };

    private readonly Button _end = new()
    {
        Text = "End demo",
        Location = new Point(190, 235),
        AutoSize = true,
        Enabled = false
    };

    private readonly ListBox _activity = new()
    {
        Location = new Point(24, 285),
        Size = new Size(560, 125),
        HorizontalScrollbar = true
    };

    public MainForm(bool startDemoSession = false)
    {
        Text = "KRIK-Remote";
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
            Text = "The permission dialog appears immediately when you start this app. You can end the local demo at any time.",
            AutoSize = false,
            Size = new Size(560, 45),
            Location = new Point(24, 125)
        };

        Controls.AddRange([heading, explanation, scope, _status, _request, _end, _activity]);
        _request.Click += (_, _) => RequestAccess();
        _end.Click += (_, _) => EndDemoSession("Local demo session ended by user.");
        FormClosing += (_, _) =>
        {
            if (_end.Enabled)
                EndDemoSession("Application closed; demo session ended.");
        };

        AddActivity("Application opened.");
        if (startDemoSession)
            StartDemoSession();
    }

    private void AddActivity(string message)
    {
        _activity.Items.Add($"{DateTime.Now:HH:mm:ss}  {message}");
        _activity.TopIndex = _activity.Items.Count - 1;
    }

    private void RequestAccess()
    {
        if (_end.Enabled) return;

        using var consent = new ConsentDialog();
        if (consent.ShowDialog(this) == DialogResult.OK)
        {
            AddActivity("User allowed the local demo request.");
            StartDemoSession();
        }
        else
        {
            AddActivity("User denied the request; no session started.");
        }
    }

    private void StartDemoSession()
    {
        if (_end.Enabled) return;

        _status.Text = "DEMO SESSION ACTIVE — local UI only";
        _status.ForeColor = Color.DarkGreen;
        _request.Enabled = false;
        _end.Enabled = true;
        AddActivity("Local demo session started with explicit user consent.");
    }

    private void EndDemoSession(string reason)
    {
        if (!_end.Enabled) return;

        _status.Text = "Status: not connected";
        _status.ForeColor = SystemColors.ControlText;
        _request.Enabled = true;
        _end.Enabled = false;
        AddActivity(reason);
    }
}
