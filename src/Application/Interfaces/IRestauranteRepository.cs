using FoodCampus.Domain;

namespace FoodCampus.Application.Interfaces;

public interface IRestauranteRepository
{
    Task AddAsync(Restaurante restaurante);
    Task<IEnumerable<Restaurante>> GetAllAsync();
}
