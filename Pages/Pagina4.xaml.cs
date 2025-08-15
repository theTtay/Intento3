using Microsoft.Maui.Controls;
using System.IO;
using Microsoft.Maui;
using Microsoft.Maui.Storage;
using System;

namespace Intento3.Pages;

public partial class Pagina4 : ContentPage
{

    public Pagina4()
	{
		InitializeComponent();
    }

    private void OnEditImageClicked_Clicked(object sender, EventArgs e)
    {

    }

    private void OnEditUsernameClicked_Clicked(object sender, EventArgs e)
    {

    }

    private void OnEditDescriptionClicked_Clicked(object sender, EventArgs e)
    {

    }

    private async void EditImage_Clicked(object sender, EventArgs e)
    {
        // Pide al usuario que elija una imagen de la galería
        var result = await FilePicker.PickAsync(new PickOptions
        {
            // Filtra para que solo se puedan seleccionar imágenes
            FileTypes = FilePickerFileType.Images,
            // Título del selector de archivos
            PickerTitle = "Selecciona una imagen de perfil"
        });

        // Si se seleccionó una imagen
        if (result != null)
        {
            // Asegúrate de que el archivo sea una imagen
            if (result.FileName.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                result.FileName.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                result.FileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                result.FileName.EndsWith(".gif", StringComparison.OrdinalIgnoreCase))
            {
                // Establece la imagen de perfil usando el camino del archivo
                ProfileImage.Source = ImageSource.FromFile(result.FullPath);
            }
            else
            {
                // Muestra una alerta si el archivo no es una imagen válida
                await DisplayAlert("Error", "Por favor, selecciona un archivo de imagen válido (JPG, PNG, GIF).", "OK");
            }
        }
    }

    private async void EditUsername_Clicked(object sender, EventArgs e)
    {
        // Muestra un prompt para que el usuario ingrese el nuevo nombre
        string newUsername = await DisplayPromptAsync("Editar Nombre de Usuario", "Ingresa tu nuevo nombre de usuario:", initialValue: Username.Text, maxLength: 50, keyboard: Keyboard.Text);

        // Si el usuario ingresó algo (no canceló y no dejó el campo vacío)
        if (newUsername != null && !string.IsNullOrWhiteSpace(newUsername))
        {
            // Actualiza el texto del Entry Username
            Username.Text = newUsername;
        }
    }

    private async void EditDescripcion_Clicked(object sender, EventArgs e)
    {
        string newDescription = await DisplayPromptAsync("Editar descripción de usuario", "Ingresa tu nueva descripción de usuario:", initialValue: Descripcion.Text, maxLength: 50, keyboard: Keyboard.Text);
        // Si el usuario ingresó algo (no canceló y no dejó el campo vacío)
        if (newDescription != null && !string.IsNullOrWhiteSpace(newDescription))
        {
            // Actualiza el texto del Entry Descripcion
            Descripcion.Text = newDescription;
        }
    }
}