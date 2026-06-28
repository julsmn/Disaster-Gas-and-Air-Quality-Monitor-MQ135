using FaceSecurityApp.Views;

namespace FaceSecurityApp;

public partial class AppShell : Shell
{
    public const string LoginRoute = "login";
    public const string RegisterRoute = "register";
    public const string DashboardRoute = "dashboard";
    public const string UserManagementRoute = "user-management";

    public AppShell()
    {
        InitializeComponent();

        RegisterRoutes();
    }

    private static void RegisterRoutes()
    {
        Routing.RegisterRoute(RegisterRoute, typeof(RegisterPage));
        Routing.RegisterRoute(DashboardRoute, typeof(DashboardPage));
        Routing.RegisterRoute(UserManagementRoute, typeof(UserManagementPage));
    }
}