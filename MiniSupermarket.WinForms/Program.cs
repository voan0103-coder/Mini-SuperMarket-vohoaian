namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Khởi chạy màn hình đăng nhập đầu tiên thay vì FormCategoryManagement
            Application.Run(new FormLogin());
        }
    }
}
