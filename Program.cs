namespace Translator
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Pencere başlığı, kaydırma çubukları ve açılır listeler de koyu görünsün
#pragma warning disable WFO5001
            Application.SetColorMode(SystemColorMode.Dark);
#pragma warning restore WFO5001

            Application.Run(new Form1());
        }
    }
}
