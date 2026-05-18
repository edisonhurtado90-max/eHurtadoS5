using eHurtadoS5.Modelos;

namespace eHurtadoS5;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // Agregar persona
    private async void OnAgregarPersonaClicked(object sender, EventArgs e)
    {
        string nombre = txtNombre.Text?.Trim() ?? string.Empty;

        string resultado = await App.PersonRepo.AddNewPerson(nombre);

        await DisplayAlert("Resultado", resultado, "OK");

        if (resultado.Contains("correctamente"))
        {
            LimpiarCampos();
            await CargarPersonas();
        }
    }

    // Mostrar personas
    private async void OnMostrarPersonasClicked(object sender, EventArgs e)
    {
        await CargarPersonas();
    }

    // Actualizar persona
    private async void OnActualizarPersonaClicked(object sender, EventArgs e)
    {
        int id = 0;
        int.TryParse(txtId.Text, out id);

        string nombre = txtNombre.Text?.Trim() ?? string.Empty;

        string resultado = await App.PersonRepo.UpdatePerson(id, nombre);

        await DisplayAlert("Resultado", resultado, "OK");

        if (resultado.Contains("correctamente"))
        {
            LimpiarCampos();
            await CargarPersonas();
        }
    }

    // Eliminar persona
    private async void OnEliminarPersonaClicked(object sender, EventArgs e)
    {
        int id = 0;
        int.TryParse(txtId.Text, out id);

        if (id <= 0)
        {
            await DisplayAlert("Aviso", "Debe seleccionar un registro.", "OK");
            return;
        }

        bool confirmar = await DisplayAlert(
            "Confirmar",
            "¿Desea eliminar este registro?",
            "Sí",
            "No");

        if (!confirmar)
            return;

        string resultado = await App.PersonRepo.DeletePerson(id);

        await DisplayAlert("Resultado", resultado, "OK");

        if (resultado.Contains("correctamente"))
        {
            LimpiarCampos();
            await CargarPersonas();
        }
    }

    // Seleccionar persona desde la lista
    private void OnPersonaSeleccionada(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Persona persona)
        {
            txtId.Text = persona.Id.ToString();
            txtNombre.Text = persona.Nombre;
        }
    }

    // Cargar personas
    private async Task CargarPersonas()
    {
        try
        {
            List<Persona> personas = await App.PersonRepo.GetAllPeople();
            cvPersonas.ItemsSource = personas;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // Limpiar controles
    private void LimpiarCampos()
    {
        txtId.Text = string.Empty;
        txtNombre.Text = string.Empty;
        cvPersonas.SelectedItem = null;
    }
}