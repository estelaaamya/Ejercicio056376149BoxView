using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio056376149BoxView
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            //Iniciamos la PaginaUno como navegacion y pagina principal o de inicio
            MainPage = new NavigationPage(new PaginaUno());
        }

    }
}