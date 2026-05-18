using SQLite;
using eHurtadoS5.Modelos;

namespace eHurtadoS5;

public class PersonRepository
{
    private readonly SQLiteAsyncConnection _database;

    // Constructor
    public PersonRepository(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);

        // Crear la tabla Persona si no existe
        _database.CreateTableAsync<Persona>().Wait();
    }

    // Método para agregar una persona
    public async Task<string> AddNewPerson(string nombre)
    {
        try
        {
            // Validar que el nombre no esté vacío
            if (string.IsNullOrWhiteSpace(nombre))
                return "Debe ingresar un nombre.";

            // Crear objeto Persona
            Persona persona = new Persona
            {
                Nombre = nombre.Trim()
            };

            // Insertar en la base de datos
            await _database.InsertAsync(persona);

            return "Registro insertado correctamente.";
        }
        catch (Exception ex)
        {
            return $"Error al insertar: {ex.Message}";
        }
    }

    // Método para obtener todas las personas
    public async Task<List<Persona>> GetAllPeople()
    {
        try
        {
            return await _database.Table<Persona>()
                                  .OrderBy(p => p.Id)
                                  .ToListAsync();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error al obtener datos: {ex.Message}");
        }
    }

    // Método para actualizar una persona
    public async Task<string> UpdatePerson(int id, string nombre)
    {
        try
        {
            // Validar selección
            if (id <= 0)
                return "Debe seleccionar un registro.";

            // Validar nombre
            if (string.IsNullOrWhiteSpace(nombre))
                return "Debe ingresar un nombre.";

            // Buscar la persona
            Persona persona = await _database.Table<Persona>()
                                             .Where(p => p.Id == id)
                                             .FirstOrDefaultAsync();

            if (persona == null)
                return "Registro no encontrado.";

            // Actualizar datos
            persona.Nombre = nombre.Trim();

            // Guardar cambios
            await _database.UpdateAsync(persona);

            return "Registro actualizado correctamente.";
        }
        catch (Exception ex)
        {
            return $"Error al actualizar: {ex.Message}";
        }
    }

    // Método para eliminar una persona
    public async Task<string> DeletePerson(int id)
    {
        try
        {
            // Validar selección
            if (id <= 0)
                return "Debe seleccionar un registro.";

            // Buscar la persona
            Persona persona = await _database.Table<Persona>()
                                             .Where(p => p.Id == id)
                                             .FirstOrDefaultAsync();

            if (persona == null)
                return "Registro no encontrado.";

            // Eliminar registro
            await _database.DeleteAsync(persona);

            return "Registro eliminado correctamente.";
        }
        catch (Exception ex)
        {
            return $"Error al eliminar: {ex.Message}";
        }
    }
}