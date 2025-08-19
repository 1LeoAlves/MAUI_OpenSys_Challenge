using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExploradorDePaises.Models;
using ExploradorDePaises.Services;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace ExploradorDePaises.ViewModels;

public partial class CountriesViewModel : ObservableObject
{
    private readonly CountryService _countryService = new();

    [ObservableProperty]
    private ObservableCollection<Country> countries = new();

    [ObservableProperty]
    private Country? selectedCountry;

    public CountriesViewModel(){}

    [RelayCommand]
    public async Task LoadCountriesAsync()
    {
        var list = await _countryService.GetCountriesAsync();
        Countries.Clear();
        foreach (var country in list)
            Countries.Add(country);
    }

    [RelayCommand]
    private async Task CountrySelectedAsync()
    {
        if (SelectedCountry == null) return;

        var currenciesJson = JsonSerializer.Serialize(SelectedCountry.Currencies.Values);

        await Shell.Current.GoToAsync(
            $"CountryDetailsPage?countryName={Uri.EscapeDataString(SelectedCountry.Name.Common)}" +
            $"&countryOfficialName={Uri.EscapeDataString(SelectedCountry.Name.Official)}" +
            $"&capital={Uri.EscapeDataString(SelectedCountry.Capital?.FirstOrDefault() ?? "")}" +
            $"&region={Uri.EscapeDataString(SelectedCountry.Region)}" +
            $"&flagUrl={Uri.EscapeDataString(SelectedCountry.Flags.Png)}" +
            $"&currencies={Uri.EscapeDataString(currenciesJson)}"
        );

        SelectedCountry = null;
    }
}
