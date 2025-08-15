namespace Intento3.Pages;

public partial class Pagina1 : ContentPage
{
	public Pagina1()
	{
		InitializeComponent();
	}

    private void task1CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox checkbox)
        {
            // Acceder al StackLayout padre del CheckBox
            if (checkbox.Parent is StackLayout parentStackLayout)
            {
                // Buscar el Label dentro de ese StackLayout
                foreach (var child in parentStackLayout.Children)
                {
                    if (child is Label taskLabel)
                    {
                        if (e.Value) // Si el CheckBox está marcado (tarea completada)
                        {
                            checkbox.IsEnabled = false; // Deshabilita el CheckBox
                            taskLabel.Opacity = 0.5;    // Opaca el Label
                        }
                        else // Si el CheckBox está desmarcado (esto no debería ocurrir si está deshabilitado)
                        {
                            // En este escenario, si el checkbox se deshabilita al marcarse,
                            // esta parte del else solo se ejecutaría si se permitiera desmarcar
                            // un checkbox deshabilitado, lo cual no es el caso aquí.
                            // Si en el futuro quieres que se pueda desmarcar y reactivar,
                            // quitarías la línea `checkbox.IsEnabled = false;` y ajustarías esta parte.
                            checkbox.IsEnabled = true;
                            taskLabel.Opacity = 1.0;
                        }
                        break; // Salir del bucle una vez que encontramos el Label
                    }
                }
            }
        }
    }

    private void task2CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {

    }

    private async void OnAddTaskClicked_Clicked(object sender, EventArgs e)
    {
        string newTaskDescription = await DisplayPromptAsync("Nueva Tarea", "¿Qué tarea deseas agregar?");

        if (!string.IsNullOrWhiteSpace(newTaskDescription))
        {
            // Crear un nuevo StackLayout para la nueva tarea
            var newStackLayout = new StackLayout { Orientation = StackOrientation.Horizontal, Spacing = 10 };

            // Crear el CheckBox para la nueva tarea
            var newCheckBox = new CheckBox();
            newCheckBox.CheckedChanged += task1CheckBox_CheckedChanged; // Asignar el mismo manejador de eventos

            // Crear el Label para la descripción de la nueva tarea
            var newLabel = new Label
            {
                Text = newTaskDescription,
                VerticalOptions = LayoutOptions.Center
            };

            // Agregar el CheckBox y el Label al nuevo StackLayout
            newStackLayout.Children.Add(newCheckBox);
            newStackLayout.Children.Add(newLabel);

            // Agregar el nuevo StackLayout al contenedor principal de tareas
            TasksContainer.Children.Add(newStackLayout);
        }
    }

    private void IrPage3_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Pagina3());
    }
}