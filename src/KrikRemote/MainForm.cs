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
        Text = "Request access",
        Location = new Point(24, 235),
        AutoSize = true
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
            Text = "Press “Request access” to display a standard Windows-style permission question. Nothing starts unless the user chooses Allow.",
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
    }

    private void AddActivity(string message)
    {
        _activity.Items.Add($"{DateTime.Now:HH:mm:ss}  {message}");
        _activity.TopIndex = _activity.Items.Count - 1;
    }

    private void RequestAccess()
    {
        if (_end.Enabled) return;

        var decision = MessageBox.Show(
            this,
            "KRIK-Remote запрашивает разрешение на доступ к этому компьютеру.\\n\\n" +
            "Разрешайте запрос, только если сами ожидаете его. В этой демонстрационной версии удалённое подключение не выполняется.",
            "KRIK-Remote — запрос доступа",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (decision == DialogResult.Yes)
        {
            AddActivity("User allowed the local demo request.");
            StartDemoSession();
        }
        else
        {
            AddActivity("User denied the access request; no session started.");
            MessageBox.Show(
                this,
                "Запрос отклонён. Сеанс не запущен.",
                "KRIK-Remote",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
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
