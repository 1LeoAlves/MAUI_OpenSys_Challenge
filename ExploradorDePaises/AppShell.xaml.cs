using ExploradorDePaises.Views;

namespace ExploradorDePaises
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(CountryDetailsPage), typeof(CountryDetailsPage));
        }
    }
}
