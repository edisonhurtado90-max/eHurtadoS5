namespace eHurtadoS5;

public partial class App : Application
{
    // Propiedad estática para acceder al repositorio
    public static PersonRepository PersonRepo { get; private set; }

    public App(PersonRepository repository)
    {
        InitializeComponent();

        // Asignar instancia del repositorio
        PersonRepo = repository;

        // Página principal
        MainPage = new AppShell();
    }
}