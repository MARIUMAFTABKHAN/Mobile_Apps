using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Controls.Handlers;
using Microsoft.Maui.Handlers;


namespace MauiApp_Contact
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            //builder.ConfigureMauiHandlers(handlers =>
            //{
            //    handlers.AddHandler(typeof(Map), typeof(MapHandler));
            //});

            builder
                .UseMauiApp<App>()
                //.UseMauiMaps()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
