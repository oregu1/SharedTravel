using CommunityToolkit.Mvvm.ComponentModel;
using SharedTravel.Models;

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
}