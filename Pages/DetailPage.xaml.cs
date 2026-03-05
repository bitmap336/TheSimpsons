using TheSimpsons.Services;

namespace TheSimpsons.Pages;

[QueryProperty(nameof(PersonajeId), "id")]
public partial class DetailPage : ContentPage
{
    private readonly IPersonajes personajes;

    public DetailPage(IPersonajes personajes)
    {
        InitializeComponent();
        this.personajes = personajes;
    }

    public int PersonajeId { get; set; }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarPersonaje(PersonajeId);
    }

    private async Task CargarPersonaje(int personajeId)
    {
        var personaje = await personajes.GetPersonajeAsync(personajeId);

        if (personaje == null)
            return;

        lblNombre.Text = personaje.Name;

        lblOcupacion.Text = personaje.Occupation;

        lblEdad.Text = "Edad: " + personaje.Age;

        lblGenero.Text = "Genero: " + personaje.Gender;

        lblEstado.Text = "Estado: " + personaje.Status;

        lblNacimiento.Text = personaje.Birthdate != null
            ? "Nacimiento: " + personaje.Birthdate.Value.ToString("yyyy-MM-dd") : "Nacimiento: desconocido";

        lblDescripcion.Text = personaje.Description;

        imgPersonaje.Source =
            "https://cdn.thesimpsonsapi.com/500" + personaje.PortraitPath;
    }
}