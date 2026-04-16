using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Shapes;
using Syncfusion.Maui.Toolkit.Hosting;

namespace PopupmenuSample
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                                .UseMauiCommunityToolkit(static options =>
                                {
                                    options.SetPopupDefaults(new DefaultPopupSettings
                                    {
                                        CanBeDismissedByTappingOutsideOfPopup = false,
                                        BackgroundColor = Colors.Transparent,
                                        Margin = 0,
                                        Padding = 0
                                    });

                                    options.SetPopupOptionsDefaults(new DefaultPopupOptionsSettings
                                    {
                                        CanBeDismissedByTappingOutsideOfPopup = false,
                                        Shape = new RoundRectangle
                                        {
                                            CornerRadius = new CornerRadius(0)
                                        },
                                        Shadow = new Shadow
                                        {
                                            Brush = Colors.Black,
                                            Offset = new(10, 10),
                                            Radius = 40,
                                            Opacity = 0.5f
                                        }
                                    });
                                })
                .ConfigureSyncfusionToolkit()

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
