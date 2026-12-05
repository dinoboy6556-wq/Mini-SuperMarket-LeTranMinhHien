namespace MiniSupermarket.WinForms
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
            using var categoryForm = new FormCategoryManagement();
            using var customerForm = new FormCustomerManagement();
            customerForm.Shown += (_, _) => categoryForm.Show(customerForm);
            Application.Run(customerForm);
        }
    }
}
