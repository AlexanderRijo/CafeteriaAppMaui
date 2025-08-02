using CafeteriaAppMaui.Model;       // Fíjate en el namespace "Models", no "Model"
using CafeteriaAppMaui.Services;
using System.Threading.Tasks;

namespace CafeteriaAppMaui
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Lanza la inicialización de la BD y los datos de prueba sin bloquear el constructor
            _ = AgregarDatosPruebaAsync();
        }

        private async Task AgregarDatosPruebaAsync()
        {
            // 1) Inicializa la conexión (asegúrate de que Init() sólo crea la conexión una vez)
            await DatabaseServices.Init();

            // 2) Consulta productos existentes
            var productos = await DatabaseServices.GetProductosAsync();

            // 3) Sólo agrega datos de prueba si la tabla está vacía
            if (productos.Count == 0)
            {
                await DatabaseServices.AddProductosAsync(new Productos { Nombre = "Yuquita", Precio = 50, cantidad = 35 });
                await DatabaseServices.AddProductosAsync(new Productos { Nombre = "Arepa", Precio = 25, cantidad = 15 });
                await DatabaseServices.AddProductosAsync (new Productos { Nombre = "Empanada", Precio = 10, cantidad = 5 });
                await DatabaseServices.AddProductosAsync(new Productos { Nombre = "Bollito de Yuca", Precio = 30, cantidad = 35 });
                await DatabaseServices.AddProductosAsync(new Productos { Nombre = "Pan con Queso", Precio = 40, cantidad = 5 });
                await DatabaseServices.AddProductosAsync(new Productos { Nombre = "Jugos", Precio = 50, cantidad = 25 });
            }
        }

        protected override Window CreateWindow(IActivationState? activationState)
            => new Window(new AppShell());
    }
}
