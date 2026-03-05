using FoodCampus.Application.Interfaces;
using FoodCampus.Domain;

namespace FoodCampus.Application.UseCases;

public class RegistrarPedidoUseCase
{
    private readonly IPedidoRepository _repository;

    public RegistrarPedidoUseCase(IPedidoRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(Pedido pedido)
    {
        if (pedido.Detalles == null || !pedido.Detalles.Any())
            throw new ArgumentException("El pedido debe contener al menos un detalle.");

        // Las validaciones de negocio (CostoEnvio >= 0 y Cantidad > 0)
        // se activan automáticamente en los setters de las entidades de dominio.
        await _repository.AddAsync(pedido);
    }
}

public class ConsultarPedidosPorUsuarioUseCase
{
    private readonly IPedidoRepository _repository;

    public ConsultarPedidosPorUsuarioUseCase(IPedidoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Pedido>> ExecuteAsync(int idUsuario)
    {
        return await _repository.GetByUserIdAsync(idUsuario);
    }
}
