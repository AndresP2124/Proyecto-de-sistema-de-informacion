using GimnasioAtlasGestionEmpleados.Data;

namespace GimnasioAtlasGestionEmpleados
{
    static class Program
    {
        [STAThread]
        static void Main()
        {

            // ? Habilitar compatibilidad con DPI alto
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                DbHelper.EnsureDatabase(); // <-- asegura la DB
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo inicializar la base de datos:\n" + ex.Message,
                    "Error DB", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Abrir primero el Login
            Application.Run(new LoginForm());
        }
    }
}