using FoodCampus.Application.Interfaces;
using FoodCampus.Domain;

namespace FoodCampus.Application.UseCases;

public class RegistrarPlatilloUseCase
{
    private readonly IPlatilloRepository _repository;

    public RegistrarPlatilloUseCase(IPlatilloRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(Platillo platillo)
    {
        if (string.IsNullOrWhiteSpace(platillo.Nombre))
            throw new ArgumentException("El nombre del platillo es obligatorio.");
        
        if (platillo.Precio < 0)
            throw new ArgumentException("El precio no puede ser negativo.");

        await _repository.AddAsync(platillo);
    }
}

public class ConsultarPlatillosPorRestauranteUseCase
{
    private readonly IPlatilloRepository _repository;

    public ConsultarPlatillosPorRestauranteUseCase(IPlatilloRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Platillo>> ExecuteAsync(int restauranteId)
    {
        return await _repository.GetByRestauranteIdAsync(restauranteId);
    }
}
