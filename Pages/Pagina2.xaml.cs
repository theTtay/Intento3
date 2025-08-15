using Intento3.Models;
using Intento3.Pages; // Asume que PageNuevaMeta está en la carpeta Views
using System.Collections.ObjectModel; // Para la lista de metas


namespace Intento3.Pages;

public partial class Pagina2 : ContentPage
{
    // Esta es la lista donde guardaremos tus metas en la memoria
    private ObservableCollection<Meta> _metas = new ObservableCollection<Meta>();

    public Pagina2()
	{
		InitializeComponent();
	}

    private void OnAgregarMetaClicked_Clicked(object sender, EventArgs e)
    {

    }

    private async void OnAddGoalClicked_Clicked(object sender, EventArgs e)
    {
        // Abrimos la página para que el usuario ingrese la nueva meta
        var nuevaMetaPage = new PageNuevaMeta();

        // Importante: Esta línea es para recibir la meta de la otra página
        nuevaMetaPage.MetaAgregada += (s, nuevaMeta) =>
        {
            if (nuevaMeta != null)
            {
                _metas.Add(nuevaMeta); // Agrega la meta a nuestra lista
                AddMetaCard(nuevaMeta); // Dibuja la tarjeta en la pantalla
            }
        };

        await Navigation.PushModalAsync(nuevaMetaPage); // Muestra la página de añadir meta

    }

    // Función para dibujar una "tarjeta" de meta en la pantalla
    private void AddMetaCard(Meta meta)
    {
        var card = new Frame
        {
            BorderColor = Colors.LightGray,
            CornerRadius = 10,
            Padding = 15,
            Margin = new Thickness(0, 5),
            HasShadow = true,
            Content = new VerticalStackLayout
            {
                Spacing = 5,
                Children =
                    {
                        new Label { Text = meta.Nombre, FontAttributes = FontAttributes.Bold, FontSize = 18 },
                        new Label { Text = meta.Descripcion, FontSize = 14 },
                    }
            }
        };

        // Si hay imagen, la añadimos a la tarjeta
        if (!string.IsNullOrEmpty(meta.ImagenPath))
        {
            ((VerticalStackLayout)card.Content).Children.Add(new Image
            {
                Source = ImageSource.FromFile(meta.ImagenPath),
                HeightRequest = 100,
                Aspect = Aspect.AspectFit,
                Margin = new Thickness(0, 10, 0, 0)
            });
        }

        // El botón "¡Cumplida!" para cada tarjeta
        var completeButton = new Button
        {
            Text = "Marcar como cumplida",
            BackgroundColor = Colors.Green,
            TextColor = Colors.White,
            Margin = new Thickness(20, 10, 20, 0),
            IsEnabled = !meta.EstaCumplida // Deshabilita si ya está cumplida
        };
        // Cuando se hace clic en el botón de cumplida
        completeButton.Clicked += (s, e) => OnGoalCompleted(meta, completeButton, card);
        ((VerticalStackLayout)card.Content).Children.Add(completeButton);

        // Si la meta ya estaba cumplida (por si la cargaras de algún lado), la marcamos visualmente
        if (meta.EstaCumplida)
        {
            card.Opacity = 0.5; // La hace un poco transparente
        }

        // Añadimos la tarjeta completa a la lista en la pantalla
        MetasContainer.Children.Add(card);
    }

    // Lo que pasa cuando una meta se marca como cumplida
    private async void OnGoalCompleted(Meta meta, Button button, Frame card)
    {
        meta.EstaCumplida = true; // Marca la meta como cumplida
        button.IsEnabled = false; // Deshabilita el botón para que no se pueda volver a hacer clic
        button.Text = "¡Cumplida!"; // Cambia el texto del botón
        button.BackgroundColor = Colors.Gray; // Cambia el color del botón
        card.Opacity = 0.5; // Hace la tarjeta semi-transparente

        // Muestra el mensaje de felicitación
        await DisplayAlert("¡Felicidades!", "¡Estás un paso más cerca del éxito!", "Ok");
    }
}