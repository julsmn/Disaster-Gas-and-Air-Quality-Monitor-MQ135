namespace FaceSecurityApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell())
        {
            Title = "MQ-135 Air Quality Monitor",
            Width = 600,
            Height = 750,
            MinimumWidth = 600,
            MinimumHeight = 750
        };

        return window;
    }
}
