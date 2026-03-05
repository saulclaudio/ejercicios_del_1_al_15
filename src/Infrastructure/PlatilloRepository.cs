using System.Data;
using Dapper;
using FoodCampus.Application.Interfaces;
using FoodCampus.Domain;

namespace FoodCampus.Infrastructure;

public class PlatilloRepository : IPlatilloRepository
{
    private readonly IDbConnection _dbConnection;

    public PlatilloRepository(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task AddAsync(Platillo platillo)
    {
        const string sql = @"
            INSERT INTO Platillo (RestauranteId, Nombre, Precio, Ingredientes)
            VALUES (@RestauranteId, @Nombre, @Precio, @Ingredientes);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        var id = await _dbConnection.QuerySingleAsync<int>(sql, platillo);
        platillo.Id = id;
    }

    public async Task<IEnumerable<Platillo>> GetByRestauranteIdAsync(int restauranteId)
    {
        const string sql = "SELECT * FROM Platillo WHERE RestauranteId = @restauranteId";
        return await _dbConnection.QueryAsync<Platillo>(sql, new { restauranteId });
    }
}
