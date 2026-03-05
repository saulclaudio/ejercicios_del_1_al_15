namespace FoodCampus.Domain;

public class Platillo
{
    public int Id { get; set; }
    public int RestauranteId { get; set; }
    public required string Nombre { get; set; }
    public decimal Precio { get; set; }
    public string? Ingredientes { get; set; }
}
