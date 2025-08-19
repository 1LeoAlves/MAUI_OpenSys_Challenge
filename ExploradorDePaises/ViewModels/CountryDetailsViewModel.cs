using CommunityToolkit.Mvvm.ComponentModel;
using ExploradorDePaises.Models;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace ExploradorDePaises.ViewModels;

[QueryProperty(nameof(CountryName), "countryName")]
[QueryProperty(nameof(CountryOfficialName), "countryOfficialName")]
[QueryProperty(nameof(Capital), "capital")]
[QueryProperty(nameof(Region), "region")]
[QueryProperty(nameof(FlagUrl), "flagUrl")]
[QueryProperty(nameof(CurrenciesJson), "currencies")]
public partial class CountryDetailsViewModel : ObservableObject
{
    [ObservableProperty] private string countryName = string.Empty;
    [ObservableProperty] private string countryOfficialName = string.Empty;
    [ObservableProperty] private string capital = string.Empty;
    [ObservableProperty] private string region = string.Empty;
    [ObservableProperty] private string flagUrl = string.Empty;
    [ObservableProperty] private string currenciesJson = string.Empty;

    public ObservableCollection<Currency> Currencies { get; set; } = new();

    partial void OnCurrenciesJsonChanged(string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            try
            {
                var list = JsonSerializer.Deserialize<List<Currency>>(value) ?? new List<Currency>();
                Currencies.Clear();
                foreach (var c in list)
                    Currencies.Add(c);
            }
            catch
            {
                Currencies.Clear();
            }
        }
    }
}
