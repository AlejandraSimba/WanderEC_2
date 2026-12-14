
namespace WanderEC;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    // En .NET MAUI moderno se crea la ventana y su página raíz mediante CreateWindow
    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Iniciamos dentro de un NavigationPage para permitir navegación con PushAsync
        var paginaInicial = new NavigationPage(new LoginPage())
        {
            BarBackgroundColor = Color.FromArgb("#DCE9E2"),
            BarTextColor = Color.FromArgb("#514B59")
        };

        return new Window(paginaInicial)
        {
            Title = "Wander EC"
        };
    }
}
