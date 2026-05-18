using SQLite;

namespace eHurtadoS5.Modelos;

public class Persona
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;
}