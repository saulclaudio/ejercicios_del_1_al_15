using FoodCampus.Application.Interfaces;
using FoodCampus.Domain;

namespace FoodCampus.Application.UseCases;

public class RegistrarRestauranteUseCase
{
    private readonly IRestauranteRepository _repository;

    public RegistrarRestauranteUseCase(IRestauranteRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(Restaurante restaurante)
    {
        // El dominio ya valida el nombre en el setter
        await _repository.AddAsync(restaurante);
    }
}

public class ConsultarRestaurantesUseCase
{
    private readonly IRestauranteRepository _repository;

    public ConsultarRestaurantesUseCase(IRestauranteRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Restaurante>> ExecuteAsync()
    {
        return await _repository.GetAllAsync();
    }
}
