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
    
        // removes underline from entry and editor (if android)
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
        {
            #if ANDROID
            handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
            #endif
        });

        Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
        {
            #if ANDROID
            handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
            #endif
        });
        
        #if DEBUG
        builder.Logging.AddDebug();
        #endif
        
        return builder.Build();
    }
}