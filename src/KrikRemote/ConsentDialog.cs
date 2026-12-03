namespace KrikRemote;

internal sealed class ConsentDialog : Form
{
    public ConsentDialog()
    {
        Text = "KRIK-Remote — запрос разрешения";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = true;
        ClientSize = new Size(440, 235);
        Font = new Font("Segoe UI", 9F);

        var heading = new Label
        {
            Text = "KRIK-Remote запрашивает разрешение",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 20)
        };
        var description = new Label
        {
            Text = "Разрешить запуск локальной демонстрации на этом компьютере?\r\n\r\n" +
                   "Важно: эта версия не подключается к другим компьютерам, " +
                   "не управляет мышью или клавиатурой, не запускает команды, " +
                   "не записывает экран и не передаёт файлы.",
            Location = new Point(20, 60),
            Size = new Size(400, 105)
        };
        var deny = new Button
        {
            Text = "Запретить",
            DialogResult = DialogResult.Cancel,
            Size = new Size(110, 32),
            Location = new Point(190, 185)
        };
        var allow = new Button
        {
            Text = "Разрешить",
            DialogResult = DialogResult.OK,
            Size = new Size(110, 32),
            Location = new Point(310, 185)
        };

        Controls.AddRange([heading, description, deny, allow]);
        AcceptButton = allow;
        CancelButton = deny;
    }
}
