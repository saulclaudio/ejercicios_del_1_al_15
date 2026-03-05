using System.Data;
using Dapper;
using FoodCampus.Application.Interfaces;
using FoodCampus.Domain;

namespace FoodCampus.Infrastructure;

public class RestauranteRepository : IRestauranteRepository
{
    private readonly IDbConnection _dbConnection;

    public RestauranteRepository(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task AddAsync(Restaurante restaurante)
    {
        const string sql = @"
            INSERT INTO Restaurante (Nombre, Especialidad, HorarioApertura, HorarioCierre)
            VALUES (@Nombre, @Especialidad, @HorarioApertura, @HorarioCierre);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        var id = await _dbConnection.QuerySingleAsync<int>(sql, restaurante);
        restaurante.Id = id;
    }

    public async Task<IEnumerable<Restaurante>> GetAllAsync()
    {
        const string sql = "SELECT * FROM Restaurante";
        return await _dbConnection.QueryAsync<Restaurante>(sql);
    }
}
