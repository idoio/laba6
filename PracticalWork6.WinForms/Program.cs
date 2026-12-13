namespace PracticalWork6.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Для .NET 6+:
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());

        // Если вдруг старый .NET, замени две строки выше на:
        // Application.EnableVisualStyles();
        // Application.SetCompatibleTextRenderingDefault(false);
        // Application.Run(new MainForm());
    }
}
