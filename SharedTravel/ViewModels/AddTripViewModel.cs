using SharedTravel.Models;
using SharedTravel.Models.Helpers;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SharedTravel.ViewModels;

public partial class AddTripViewModel : ObservableObject
{
    //  New trip
    public Trip Trip { get; } = new Trip
    {
        StartDate = DateTime.Today,
        EndDate = DateTime.Today,
    };
    
    [ObservableProperty]
    private City _newCity = new City();
    [ObservableProperty]
    private Participant _newParticipant = new Participant();
    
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

    [RelayCommand]
    private void AddCity()
    {
        var city = NewCity;
        
        if(string.IsNullOrWhiteSpace(city.Name))
            return; 
        
        city.Name = city.Name.Trim();
        city.TripId = Trip.Id;
        
        Trip.Cities.Add(city);
        NewCity = new City(); // После добавления NewCity заменяется новым объектом. Уведомление об этой замене заставит привязку прочитать его пустое Name — поле ввода очистится.
    }

    [RelayCommand]
    private void AddParticipant()
    {
        var participant = NewParticipant;
        
        if(string.IsNullOrWhiteSpace(participant.Name))
            return;
        
        participant.Name = participant.Name.Trim();
        participant.TripId = Trip.Id;
        
        Trip.Participants.Add(participant);
        NewParticipant = new Participant(); // Очищаем input после ввода, создавая новый объект.
    }
}