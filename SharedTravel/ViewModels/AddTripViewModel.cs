using SharedTravel.Models;
using SharedTravel.Models.Helpers;

namespace SharedTravel.ViewModels;

public class AddTripViewModel
{
    //  COLLECTIONS
    public List<CountryOption> Countries { get; } =
        Enum.GetValues<CountryCode>()
            .Select(c => new CountryOption { Value = c, Name = c.GetDescription() })
            .OrderBy(o => o.Name)
            .ToList();

    public List<CurrencyCode> Currencies { get; } =
        Enum.GetValues<CurrencyCode>().ToList();

    //  FIELDS
    public CountryOption? SelectedCountry
    {
        get => Countries.FirstOrDefault(
            country => country.Value == Trip.CountryCode);
        set
        {
            if(value != null)
                Trip.CountryCode = value.Value;
        }
    }
    
    //  New trip
    public Trip Trip { get; } = new Trip
    {
        StartDate = DateTime.Today,
        EndDate = DateTime.Today,
    };
}