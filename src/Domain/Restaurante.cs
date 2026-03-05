namespace FoodCampus.Domain;

public class Restaurante
{
    public int Id { get; set; }

    public required string Nombre 
    { 
        get => field;
        set 
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre del restaurante es obligatorio.");
            field = value;
        }
    }

    public string? Especialidad { get; set; }
    public TimeSpan? HorarioApertura { get; set; }
    public TimeSpan? HorarioCierre { get; set; }
}
