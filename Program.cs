using SistemaInventario.Data;
using SistemaInventario.Forms;

namespace SistemaInventario;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // Inicializar la base de datos
        try
        {
            DatabaseContext.InitializeDatabase();
            DataSeeder.Seed();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al conectar con la base de datos:\n{ex.Message}\n\nAsegúrese de que SQL Server esté ejecutándose.", 
                "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new FrmLogin());
        
        // MODO DIAGNÓSTICO
        // AllocConsole(); 
        // TestConnection.Run();
    }
}