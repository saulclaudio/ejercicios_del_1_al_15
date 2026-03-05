using FoodCampus.Domain;

namespace FoodCampus.Application.Interfaces;

public interface IPedidoRepository
{
    Task AddAsync(Pedido pedido);
    Task<IEnumerable<Pedido>> GetByUserIdAsync(int userId);
}
