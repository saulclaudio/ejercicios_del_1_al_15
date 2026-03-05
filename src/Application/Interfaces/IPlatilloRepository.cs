using FoodCampus.Domain;

namespace FoodCampus.Application.Interfaces;

public interface IPlatilloRepository
{
    Task AddAsync(Platillo platillo);
    Task<IEnumerable<Platillo>> GetByRestauranteIdAsync(int restauranteId);
}
