using System.Data;
using Dapper;
using FoodCampus.Application.Interfaces;
using FoodCampus.Domain;

namespace FoodCampus.Infrastructure;

public class PedidoRepository : IPedidoRepository
{
    private readonly IDbConnection _dbConnection;

    public PedidoRepository(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task AddAsync(Pedido pedido)
    {
        if (_dbConnection.State != ConnectionState.Open) _dbConnection.Open();
        
        using var transaction = _dbConnection.BeginTransaction();
        try
        {
            // El campo en la tabla es IdUsuario (según create_tables.sql)
            const string sqlPedido = @"
                INSERT INTO Pedido (IdUsuario, FechaHora, CostoEnvio)
                VALUES (@IdUsuario, @FechaHora, @CostoEnvio);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            var idPedido = await _dbConnection.QuerySingleAsync<int>(sqlPedido, pedido, transaction);
            pedido.IdPedido = idPedido;

            const string sqlDetalle = @"
                INSERT INTO DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal)
                VALUES (@IdPedido, @IdPlatillo, @Cantidad, @Subtotal);";

            if (pedido.Detalles != null)
            {
                foreach (var detalle in pedido.Detalles)
                {
                    detalle.IdPedido = idPedido;
                    await _dbConnection.ExecuteAsync(sqlDetalle, detalle, transaction);
                }
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<IEnumerable<Pedido>> GetByUserIdAsync(int userId)
    {
        // Usamos IdUsuario en el WHERE para coincidir con el esquema
        const string sql = @"
            SELECT p.*, d.* 
            FROM Pedido p
            LEFT JOIN DetallePedido d ON p.IdPedido = d.IdPedido
            WHERE p.IdUsuario = @userId";

        var pedidoDict = new Dictionary<int, Pedido>();

        await _dbConnection.QueryAsync<Pedido, DetallePedido, Pedido>(
            sql,
            (pedido, detalle) =>
            {
                if (!pedidoDict.TryGetValue(pedido.IdPedido, out var currentPedido))
                {
                    currentPedido = pedido;
                    currentPedido.Detalles = new List<DetallePedido>();
                    pedidoDict.Add(currentPedido.IdPedido, currentPedido);
                }

                if (detalle != null && detalle.IdDetalle != 0)
                {
                    currentPedido.Detalles.Add(detalle);
                }

                return currentPedido;
            },
            new { userId },
            splitOn: "IdDetalle"
        );

        return pedidoDict.Values;
    }
}
