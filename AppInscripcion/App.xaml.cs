using AppInscripcion.Services;
using AppInscripcion.Views;
using Microsoft.Extensions.DependencyInjection;

namespace AppInscripcion
{
    public partial class App : Application
    {
        public static DatabaseService Database { get; private set; }
        public App()
        {
            InitializeComponent();
            Database = new DatabaseService();
            Database = new DatabaseService();

            MainPage = new NavigationPage(new LoginPage());
        }

        protected override async void OnStart()
        {
            await Database.Init();
            await Database.SeedData();
        }
    }
}