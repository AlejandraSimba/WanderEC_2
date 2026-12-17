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
        // Iniciamos en la pantalla de selección de perfil dentro de un NavigationPage
        var paginaInicial = new NavigationPage(new BienvenidaPage())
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