using CommunityToolkit.Maui.Markup;
using Microsoft.Extensions.Logging;

namespace SproutNET10;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkitMarkup()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("ArchivoBlack-Regular.ttf", "ArchivoBlackRegular");
                fonts.AddFont("FA7-FreeSolid900.otf", "FASolid");
                fonts.AddFont("calibri.ttf", "CNormal");
                fonts.AddFont("calibrib.ttf", "CBold");
                fonts.AddFont("calibrii.ttf", "CItalic");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}