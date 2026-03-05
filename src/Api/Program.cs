using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using FoodCampus.Application.Interfaces;
using FoodCampus.Application.UseCases;
using FoodCampus.Infrastructure;
using FoodCampus.Domain;

namespace FoodCampus.Api;

class Program
{
    private static IServiceProvider? _serviceProvider;

    static async Task Main(string[] args)
    {
        ConfigureServices();

        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("=== FoodCampus: Delivery Universitario ===");
            Console.WriteLine("1. Registrar restaurante");
            Console.WriteLine("2. Ver restaurantes");
            Console.WriteLine("3. Registrar platillo en un restaurante");
            Console.WriteLine("4. Ver platillos de un restaurante");
            Console.WriteLine("5. Registrar pedido");
            Console.WriteLine("6. Ver pedidos por usuario");
            Console.WriteLine("7. Salir");
            Console.Write("\nSeleccione una opción: ");

            var option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    await RegistrarRestaurante();
                    break;
                case "2":
                    await VerRestaurantes();
                    break;
                case "3":
                    await RegistrarPlatillo();
                    break;
                case "4":
                    await VerPlatillos();
                    break;
                case "5":
                    await RegistrarPedido();
                    break;
                case "6":
                    await VerPedidosPorUsuario();
                    break;
                case "7":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Presione Enter para continuar...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    private static void ConfigureServices()
    {
        var services = new ServiceCollection();

        // Configuración de la Base de Datos Somee
        string connectionString = "workstation id=claudio2007.mssql.somee.com;packet size=4096;user id=saul07_SQLLogin_1;pwd=95km163usb;data source=claudio2007.mssql.somee.com;persist security info=False;initial catalog=claudio2007;TrustServerCertificate=True";
        services.AddTransient<IDbConnection>(_ => new SqlConnection(connectionString));

        // Repositorios
        services.AddTransient<IRestauranteRepository, RestauranteRepository>();
        services.AddTransient<IPedidoRepository, PedidoRepository>();
        services.AddTransient<IPlatilloRepository, PlatilloRepository>();

        // Casos de Uso
        services.AddTransient<RegistrarRestauranteUseCase>();
        services.AddTransient<ConsultarRestaurantesUseCase>();
        services.AddTransient<RegistrarPedidoUseCase>();
        services.AddTransient<ConsultarPedidosPorUsuarioUseCase>();
        services.AddTransient<RegistrarPlatilloUseCase>();
        services.AddTransient<ConsultarPlatillosPorRestauranteUseCase>();

        _serviceProvider = services.BuildServiceProvider();
    }

    private static async Task RegistrarRestaurante()
    {
        Console.WriteLine("\n--- Registrar Restaurante ---");
        Console.Write("Nombre: ");
        string? nombre = Console.ReadLine();
        Console.Write("Especialidad: ");
        string? especialidad = Console.ReadLine();

        var useCase = _serviceProvider!.GetRequiredService<RegistrarRestauranteUseCase>();
        
        try
        {
            var restaurante = new Restaurante { Nombre = nombre ?? "", Especialidad = especialidad };
            await useCase.ExecuteAsync(restaurante);
            Console.WriteLine("\nRestaurante registrado correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
        
        Console.WriteLine("\nPresione Enter para continuar...");
        Console.ReadLine();
    }

    private static async Task VerRestaurantes()
    {
        Console.WriteLine("\n--- Listado de Restaurantes ---");
        var useCase = _serviceProvider!.GetRequiredService<ConsultarRestaurantesUseCase>();
        var restaurantes = await useCase.ExecuteAsync();

        if (!restaurantes.Any())
        {
            Console.WriteLine("No hay restaurantes registrados.");
        }
        else
        {
            foreach (var r in restaurantes)
            {
                Console.WriteLine($"[{r.Id}] {r.Nombre} - {r.Especialidad}");
            }
        }

        Console.WriteLine("\nPresione Enter para continuar...");
        Console.ReadLine();
    }

    private static async Task RegistrarPlatillo()
    {
        Console.WriteLine("\n--- Registrar Platillo ---");
        Console.Write("ID del Restaurante: ");
        if (!int.TryParse(Console.ReadLine(), out int restauranteId))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        Console.Write("Nombre del Platillo: ");
        string? nombre = Console.ReadLine();
        Console.Write("Precio: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal precio))
        {
            Console.WriteLine("Precio no válido.");
            return;
        }
        Console.Write("Ingredientes: ");
        string? ingredientes = Console.ReadLine();

        var useCase = _serviceProvider!.GetRequiredService<RegistrarPlatilloUseCase>();

        try
        {
            var platillo = new Platillo 
            { 
                RestauranteId = restauranteId, 
                Nombre = nombre ?? "", 
                Precio = precio, 
                Ingredientes = ingredientes 
            };
            await useCase.ExecuteAsync(platillo);
            Console.WriteLine("\nPlatillo registrado correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }

        Console.WriteLine("\nPresione Enter para continuar...");
        Console.ReadLine();
    }

    private static async Task VerPlatillos()
    {
        Console.WriteLine("\n--- Platillos por Restaurante ---");
        Console.Write("Ingrese ID del Restaurante: ");
        if (!int.TryParse(Console.ReadLine(), out int restauranteId))
        {
            Console.WriteLine("ID no válido.");
            return;
        }

        var useCase = _serviceProvider!.GetRequiredService<ConsultarPlatillosPorRestauranteUseCase>();
        var platillos = await useCase.ExecuteAsync(restauranteId);

        if (!platillos.Any())
        {
            Console.WriteLine("\nEste restaurante no tiene platillos registrados.");
        }
        else
        {
            foreach (var p in platillos)
            {
                Console.WriteLine($"\nID: {p.Id} | Nombre: {p.Nombre} | Precio: ${p.Precio}");
                Console.WriteLine($"Ingredientes: {p.Ingredientes}");
            }
        }

        Console.WriteLine("\nPresione Enter para continuar...");
        Console.ReadLine();
    }

    private static async Task RegistrarPedido()
    {
        Console.WriteLine("\n--- Registrar Pedido ---");
        Console.Write("ID Usuario: ");
        int idUsuario = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Costo de Envío: ");
        decimal costoEnvio = decimal.Parse(Console.ReadLine() ?? "0");

        var pedido = new Pedido { IdUsuario = idUsuario, CostoEnvio = costoEnvio };

        Console.Write("¿Cuántos tipos de platillos desea agregar? ");
        int n = int.Parse(Console.ReadLine() ?? "0");

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Detalle {i + 1}:");
            Console.Write("  ID Platillo: ");
            int idPlatillo = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("  Cantidad: ");
            int cantidad = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("  Subtotal: ");
            decimal subtotal = decimal.Parse(Console.ReadLine() ?? "0");

            pedido.Detalles.Add(new DetallePedido 
            { 
                IdPlatillo = idPlatillo, 
                Cantidad = cantidad, 
                Subtotal = subtotal 
            });
        }

        var useCase = _serviceProvider!.GetRequiredService<RegistrarPedidoUseCase>();
        
        try
        {
            await useCase.ExecuteAsync(pedido);
            Console.WriteLine("\nPedido registrado correctamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }

        Console.WriteLine("\nPresione Enter para continuar...");
        Console.ReadLine();
    }

    private static async Task VerPedidosPorUsuario()
    {
        Console.WriteLine("\n--- Ver Pedidos por Usuario ---");
        Console.Write("Ingrese ID del Usuario: ");
        int idUsuario = int.Parse(Console.ReadLine() ?? "0");

        var useCase = _serviceProvider!.GetRequiredService<ConsultarPedidosPorUsuarioUseCase>();
        var pedidos = await useCase.ExecuteAsync(idUsuario);

        if (!pedidos.Any())
        {
            Console.WriteLine("\nEste usuario no tiene pedidos registrados.");
        }
        else
        {
            foreach (var p in pedidos)
            {
                Console.WriteLine($"\nPedido ID: {p.IdPedido} | Fecha: {p.FechaHora} | Envío: ${p.CostoEnvio}");
                Console.WriteLine("Detalles:");
                foreach (var d in p.Detalles)
                {
                    Console.WriteLine($"  - Platillo ID: {d.IdPlatillo} | Cantidad: {d.Cantidad} | Subtotal: ${d.Subtotal}");
                }
            }
        }

        Console.WriteLine("\nPresione Enter para continuar...");
        Console.ReadLine();
    }
}
