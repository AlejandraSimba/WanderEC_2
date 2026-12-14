using Microsoft.Extensions.Logging;

namespace WanderEC;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                // Fuentes base incluidas en la plantilla .NET MAUI
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        // Habilita registros de depuración en consola solo durante el desarrollo
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}