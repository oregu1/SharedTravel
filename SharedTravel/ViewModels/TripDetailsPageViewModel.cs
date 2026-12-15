using CommunityToolkit.Mvvm.ComponentModel;
using SharedTravel.Models;
using CommunityToolkit.Mvvm.Input;
using SharedTravel.Pages;

namespace SharedTravel.ViewModels;

public partial class TripDetailsPageViewModel : ObservableObject, IQueryAttributable
{
    [ObservableProperty]
    private Trip? _trip;
    
    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("Trip", out var value) &&
            value is Trip trip)
        {
            Trip = trip;
        }
    }
    
    [RelayCommand]
    private async Task OpenAddExpensePage()
    {
        if (Trip is null)
            return;

        await Shell.Current.GoToAsync(
            nameof(AddExpensePage),
            new ShellNavigationQueryParameters
            {
                ["Trip"] = Trip
            });
    }
}