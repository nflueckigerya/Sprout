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
    
        // removes underline and sets cursor color for entry and editor (if android)
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("CustomEntry", (handler, view) =>
        {
        #if ANDROID
            // Removes the underline
            handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);

            // Fixes the cursor color and selection handles
            if (Android.OS.Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.Q)
            {
                var whiteColor = Android.Graphics.Color.White;
        
                handler.PlatformView.TextCursorDrawable?.SetTint(whiteColor);
                handler.PlatformView.TextSelectHandle?.SetTint(whiteColor);
                handler.PlatformView.TextSelectHandleLeft?.SetTint(whiteColor);
                handler.PlatformView.TextSelectHandleRight?.SetTint(whiteColor);
            }
        #endif
        });

        Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping("CustomEditor", (handler, view) =>
        {
        #if ANDROID
            // Removes the underline
            handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);

            // Fixes the cursor color and selection handles
            if (Android.OS.Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.Q)
            {
                var whiteColor = Android.Graphics.Color.White;

                handler.PlatformView.TextCursorDrawable?.SetTint(whiteColor);
                handler.PlatformView.TextSelectHandle?.SetTint(whiteColor);
                handler.PlatformView.TextSelectHandleLeft?.SetTint(whiteColor);
                handler.PlatformView.TextSelectHandleRight?.SetTint(whiteColor);
            }
        #endif
        });
        
        #if DEBUG
        builder.Logging.AddDebug();
        #endif
        
        return builder.Build();
    }
}