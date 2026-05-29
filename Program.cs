namespace WinForms_Microsoft_10
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }

    public static class CurrentUser
    {
        public static Models.User user = new Models.User { Id = -1, Name = "", Role = 0 };
    }

    public static class Helper
    {
        public static void PrintError(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
        }

        public static string imagePath = "C:\\Users\\ISP-PROG\\source\\repos\\WinForms_Microsoft_10\\WinForms_Microsoft_10\\Images\\";
    }
}