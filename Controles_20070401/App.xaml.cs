using Microsoft.Extensions.DependencyInjection;

namespace Controles_20070401
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new EjemploControles();
        }
    }
}