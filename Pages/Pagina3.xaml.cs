namespace Intento3.Pages;

public partial class Pagina3 : ContentPage
{
    // Las opciones de la ruleta que se mostrarán en el mensaje
    private List<string> _rouletteOptions = new List<string>
    {
        "Aprender una nueva receta de cocina",
        "Tener una noche de SelfCare",
        "Llamar a un amigo que no he visto hace tiempo",
        "Hacer 15 minutos de yoga o meditación",
        "Escribir 5 minutos en un diario de gratitud",
        "Explorar un parque o sendero cercano"
    };

    private Random _random = new Random();
    private bool _isSpinning = false; // Bandera para evitar giros múltiples

    public Pagina3()    
	{
		InitializeComponent();
	}

    private void SpinRouletteButton_Clicked(object sender, EventArgs e)
    {

    }

    private void AddRouletteTaskButton_Clicked(object sender, EventArgs e)
    {

    }

    private async void SpinRouletteButton_Clicked_1(object sender, EventArgs e)
    {
        if (_isSpinning) return; // Evitar múltiples clics mientras gira

        _isSpinning = true;
        SpinRouletteButton.IsEnabled = false; // Deshabilitar el botón de girar

        SelectedOptionLabel.Text = "¡Girando la rueda del destino...";
        RouletteImage.Rotation = 0; // Reiniciar la rotación al inicio

        // Calcular la rotación total.
        // Queremos que gire varias veces (por ejemplo, 3-5 vueltas completas)
        // más la rotación necesaria para aterrizar en una opción específica.
        int fullSpins = _random.Next(3, 6); // 3 a 5 vueltas completas
        double totalDegreesForOptions = 360.0 / _rouletteOptions.Count; // Grados por opción

        // Seleccionar aleatoriamente el índice de la opción final
        int selectedOptionIndex = _random.Next(_rouletteOptions.Count);
        string finalTask = _rouletteOptions[selectedOptionIndex];

        // Calcular la rotación para la opción seleccionada.
        // Asumimos que la primera opción está centrada en 0 grados (o la parte superior).
        // Ajusta este cálculo si tus opciones no están distribuidas simétricamente
        // o si tu imagen tiene una orientación inicial diferente.
        // La ruleta gira en sentido horario. 0 grados es arriba.
        // Si tienes 6 opciones, cada una ocupa 60 grados.
        // Option 0: 0-60, Option 1: 60-120, etc.
        // Para que el puntero apunte al centro de la opción, ajustamos:
        // Por ejemplo, para la opción 0, queremos que termine en 30 grados.
        // Para la opción 1, en 90 grados, etc.
        double targetRotationForOption = selectedOptionIndex * totalDegreesForOptions + (totalDegreesForOptions / 2);

        // La animación de rotación va en sentido horario.
        // Ajustamos para que la opción elegida quede en la parte superior (0 grados, donde está el puntero).
        // La ruleta en la imagen tiene su primera opción ("Sorpresa 1") en la parte superior derecha.
        // Si queremos que "Sorpresa 1" quede justo bajo el puntero (arriba), su centro debe rotar a 0 grados.
        // Si "Sorpresa 1" empieza en el rango de 0-60 grados, y queremos que su centro (30 grados) rote a 0,
        // entonces el TargetRotation debe ser 360 - (la posición inicial de su centro).
        // Si la ruleta tiene 6 opciones, cada una es de 60 grados.
        // Opción 0 (Sorpresa 1): 0-60. Centro en 30 grados.
        // Opción 1 (Sorpresa 2): 60-120. Centro en 90 grados.
        // Y así.
        // Para que la opción seleccionada esté "arriba" (en 0 grados), necesitamos rotar la ruleta
        // de modo que el centro de esa opción se mueva a 0 grados.
        // Si la opción 0 (Sorpresa 1) está en el segmento 0-60 y su centro en 30,
        // y queremos que el puntero (que está a 0 grados) apunte a Sorpresa 1,
        // necesitamos que el segmento de Sorpresa 1 rote hasta que el puntero lo señale.
        // El cálculo debe ser inverso: si el puntero está fijo en la parte superior,
        // necesitamos que el centro de la sección ganadora rote a 360 grados (o 0 grados).
        // Por ejemplo, si _rouletteOptions[0] es "Sorpresa 1", y el centro de esa está a 30 grados de 0.
        // La rotación final que queremos es que el centro de la sección seleccionada (targetRotationForOption)
        // se mueva a la posición del puntero.

        // Supongamos que el puntero está a 0 grados (arriba).
        // Queremos que el centro de la opción ganadora apunte al puntero.
        // Por lo tanto, la rotación final de la imagen debe ser tal que el centro de la opción
        // se alinee con 0 grados.
        // Si la opción ganadora está en 'targetRotationForOption' (su centro),
        // y queremos que llegue a 0, la rotación necesaria es: 360 - targetRotationForOption.
        double rotationToTarget = 360 - targetRotationForOption;

        // Sumar vueltas completas y la rotación hacia la opción.
        // La rotación inicial es 0, y gira en sentido horario.
        double finalRotation = (fullSpins * 360) + rotationToTarget;

        // Animar la rotación
        await RouletteImage.RelRotateTo(finalRotation, 3000, Easing.CubicOut); // Gira en 3 segundos con una desaceleración

        SelectedOptionLabel.Text = $"¡Qué buena idea! Escogiste: {finalTask}";
        SpinRouletteButton.IsEnabled = true; // Habilitar el botón de girar de nuevo
        _isSpinning = false;
    }
}