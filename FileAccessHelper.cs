using System.IO;

namespace eHurtadoS5;

public static class FileAccessHelper
{
    // Nombre del archivo de base de datos
    public const string DbFileName = "Personas.db3";

    // Ruta completa donde se guardará la base de datos
    public static string GetLocalFilePath(string filename)
    {
        string ruta = Path.Combine(FileSystem.AppDataDirectory, filename);
        return ruta;
    }
}