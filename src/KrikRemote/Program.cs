namespace KrikRemote;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // The user explicitly starts the app; show its clearly branded consent
        // dialog before opening the demo window. No background startup is added.
        using var consent = new ConsentDialog();
        if (consent.ShowDialog() != DialogResult.OK)
            return;

        Application.Run(new MainForm(startDemoSession: true));
    }
}
