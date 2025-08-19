using ExploradorDePaises.ViewModels;

namespace ExploradorDePaises.Views;

public partial class CountryDetailsPage : ContentPage
{
    public CountryDetailsPage(CountryDetailsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
