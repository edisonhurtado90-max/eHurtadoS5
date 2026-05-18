using Microsoft.Extensions.Logging;

namespace eHurtadoS5;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Ruta de la base de datos
        string dbPath = FileAccessHelper.GetLocalFilePath(FileAccessHelper.DbFileName);

        // Registrar el repositorio como servicio singleton
        builder.Services.AddSingleton(new PersonRepository(dbPath));

        return builder.Build();
    }
}