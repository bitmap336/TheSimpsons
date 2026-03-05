using TheSimpsons.Pages;
using TheSimpsons.Services;

namespace TheSimpsons
{
    public partial class MainPage : ContentPage
    {
        private readonly IPersonajes personajes;

        public MainPage(IPersonajes personajes)
        {
            InitializeComponent();
            this.personajes = personajes;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            CargarMenu();
        }

        private async void CargarMenu()
        {
            var resultado = await personajes.GetPersonajesAsync();

            Grid gridMenu = new Grid
            {
                ColumnSpacing = 10,
                RowSpacing = 10,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Fill
            };

            for (int i = 0; i < 3; i++)
            {
                gridMenu.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = GridLength.Star
                });
            }

            int index = 0;

            foreach (var personaje in resultado)
            {
                int row = index / 3;
                int column = index % 3;

                if (gridMenu.RowDefinitions.Count <= row)
                {
                    gridMenu.RowDefinitions.Add(new RowDefinition
                    {
                        Height = GridLength.Auto
                    });
                }

                ImageButton imageButton = new ImageButton
                {
                    Source = $"https://cdn.thesimpsonsapi.com/200{personaje.PortraitPath}",
                    HeightRequest = 90,
                    WidthRequest = 90,
                    Aspect = Aspect.AspectFill,
                    BackgroundColor = Colors.Transparent
                };

                imageButton.Clicked += async (s, e) =>
                {
                    await Shell.Current.GoToAsync($"{nameof(DetailPage)}?id={personaje.Id}");
                };

                Grid.SetRow(imageButton, row);
                Grid.SetColumn(imageButton, column);

                gridMenu.Children.Add(imageButton);

                index++;
            }

            stcMenu.Children.Add(gridMenu);
        }
    }
}