using SharedTravel.Models;
using SharedTravel.Models.Helpers;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SharedTravel.Data;
using System.Globalization;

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

    [RelayCommand]
    private async Task AddTripToDb(string? budgetText)
    {
        // Trip name validation
        if (string.IsNullOrWhiteSpace(Trip.Name))
        {
            await Shell.Current.DisplayAlertAsync(
            "Attention",
            "Enter trip name.",
            "OK");
            return;
        }
        
        // Trip dates validation
        if (Trip.EndDate < Trip.StartDate || (Trip.StartDate == default))
        {
            await Shell.Current.DisplayAlertAsync(
            "Attention",
            "Enter proper date",
            "OK");
            
            return;
        }
        
        // Trip budget validation
        if (!decimal.TryParse(budgetText, NumberStyles.Number, CultureInfo.CurrentCulture, out var budget) ||
            budget <= 0)
        {
            await Shell.Current.DisplayAlertAsync(
                "Attention",
                "Enter a budget greater than zero.",
                "OK");

            return;
        }

        Trip.PlannedBudget = budget;

        //  Cities validation
        if (Trip.Cities.Count == 0)
        {
            await Shell.Current.DisplayAlertAsync(
            "Attention",
            "Add at least 1 city",
            "OK");
            return;
        }
        
        //  Participants validation
        if (Trip.Participants.Count == 0)
        {
            await Shell.Current.DisplayAlertAsync(
                "Attention",
                "Add at least 1 participant",
                "OK");
            return;
        }

        //  Add new trip to SQL
        Trip.Name = Trip.Name.Trim();
        try
        {
            using var db = new AppDbContext();

            db.Trips.Add(Trip);
            await db.SaveChangesAsync();
        }
        catch (Exception e)
        {
            System.Diagnostics.Debug.WriteLine(e);

            await Shell.Current.DisplayAlertAsync(
                "Error",
                "Failed to save the trip. Please try again.",
                "OK");
            return;
        }

        await Shell.Current.GoToAsync("..");
    }
}