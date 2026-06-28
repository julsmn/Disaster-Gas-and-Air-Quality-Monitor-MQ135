using FaceSecurityApp.Controls;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;

namespace FaceSecurityApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                .ConfigureMauiHandlers(_ =>
                {
                    EntryHandler.Mapper.AppendToMapping("BorderlessEntry", (handler, view) =>
                    {
                        if (view is not BorderlessEntry)
                            return;

#if WINDOWS
                        var textBox = handler.PlatformView;
                        var transparentBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);

                        textBox.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
                        textBox.Padding = new Microsoft.UI.Xaml.Thickness(0);
                        textBox.Background = transparentBrush;
                        textBox.Resources["TextControlBorderThemeThickness"] = new Microsoft.UI.Xaml.Thickness(0);
                        textBox.Resources["TextControlBorderThemeThicknessFocused"] = new Microsoft.UI.Xaml.Thickness(0);
#endif
                    });

                    PickerHandler.Mapper.AppendToMapping("BorderlessPicker", (handler, view) =>
                    {
                        if (view is not BorderlessPicker)
                            return;

#if WINDOWS
                        var comboBox = handler.PlatformView;
                        var transparentBrush = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);

                        comboBox.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
                        comboBox.Padding = new Microsoft.UI.Xaml.Thickness(0);
                        comboBox.Background = transparentBrush;
                        comboBox.MinHeight = 0;
                        comboBox.VerticalContentAlignment = Microsoft.UI.Xaml.VerticalAlignment.Center;
                        comboBox.Resources["ComboBoxBorderThemeThickness"] = new Microsoft.UI.Xaml.Thickness(0);
                        comboBox.Resources["ComboBoxBorderThemeThicknessFocused"] = new Microsoft.UI.Xaml.Thickness(0);
#endif
                    });
                });

#if DEBUG
            //builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
