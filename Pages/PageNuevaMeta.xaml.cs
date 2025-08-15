using Intento3.Models;
using Microsoft.Maui.Controls;
using System.IO; // Para guardar la imagen

namespace Intento3.Pages;

public partial class PageNuevaMeta : ContentPage
{
    // Este evento se usa para enviar la nueva meta de vuelta a Page2
    public event EventHandler<Meta> MetaAgregada;
    private string _selectedImagePath; // Para guardar la ruta de la imagen seleccionada

    public PageNuevaMeta()
	{
		InitializeComponent();
	}

    private async void OnSelectImageClicked_Clicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Selecciona una imagen",
                FileTypes = FilePickerFileType.Images // Solo permite seleccionar imágenes
            });

            if (result != null)
            {
                // Copiamos la imagen a una ubicación permanente en la app
                var newFileName = Guid.NewGuid().ToString() + Path.GetExtension(result.FileName);
                var appDataDir = FileSystem.AppDataDirectory;
                _selectedImagePath = Path.Combine(appDataDir, newFileName);

                using (var stream = await result.OpenReadAsync())
                using (var newStream = File.OpenWrite(_selectedImagePath))
                {
                    await stream.CopyToAsync(newStream); // Copia el archivo
                }

                SelectedImage.Source = ImageSource.FromFile(_selectedImagePath); // Muestra la imagen
                SelectedImage.IsVisible = true; // Hace visible el control de imagen
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo seleccionar la imagen: {ex.Message}", "Ok");
        }
    }

    private async void OnAddGoalConfirmedClicked_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreEntry.Text))
        {
            await DisplayAlert("Error", "Por favor, ingresa el nombre de la meta.", "Ok");
            return;
        }

        // Creamos el objeto Meta con los datos ingresados
        var nuevaMeta = new Meta
        {
            Nombre = NombreEntry.Text,
            Descripcion = DescripcionEditor.Text,
            ImagenPath = _selectedImagePath,
            EstaCumplida = false // Por defecto, una meta nueva no está cumplida
        };

        // Disparamos el evento para que Page2 reciba esta nueva meta
        MetaAgregada?.Invoke(this, nuevaMeta);

        await Navigation.PopModalAsync(); // Cerramos esta ventana
    }

    private async void OnCancelClicked_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync(); // Cerramos esta ventana sin agregar nada
    }
}