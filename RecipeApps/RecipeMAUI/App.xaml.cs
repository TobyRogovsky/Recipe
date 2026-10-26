using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

namespace RecipeMAUI
{
    public partial class App : Application
    {
        public static bool Loggedin = false;
        public static string ConnstringSetting = "";
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}