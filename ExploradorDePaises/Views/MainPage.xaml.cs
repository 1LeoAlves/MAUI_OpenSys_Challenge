using ExploradorDePaises.ViewModels;

namespace ExploradorDePaises.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            var vm = BindingContext as CountriesViewModel;
            if (vm != null && vm.Countries.Count == 0)
                await vm.LoadCountriesAsync();
        }
    }

}
