using System.ComponentModel.DataAnnotations.Schema;
using SharedTravel.Models.Helpers;
using System.Collections.ObjectModel;

namespace SharedTravel.Models;

public class Trip
{
    //  FIELDS
    public Guid  Id { get; set; } = Guid.NewGuid(); // TODO: Change it via SQL or another way
    public string Name { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public CountryCode CountryCode { get; set; } = CountryCode.US;
    
    //  COLLECTIONS
    public ObservableCollection<City> Cities { get; set; } = new ObservableCollection<City>();
    public ObservableCollection<Participant> Participants { get; set; } = new ObservableCollection<Participant>();
    public ObservableCollection<Expense> Expenses { get; set; } = new ObservableCollection<Expense>();
    public ObservableCollection<Settlement> Settlements { get; set; } = new ObservableCollection<Settlement>();

    // Только для показа на экране: название страны считается из CountryCode, поля помеченные аттрибутом [NotMapped] в базе не хранится, только на клиенте.
    [NotMapped]
    public string CountryName => CountryCode.GetDescription();
    [NotMapped]
    public string CitiesNames => string.Join(", ", Cities.Select(c => c.Name));
    [NotMapped]
    public int DurationDays =>
        (EndDate.Date - StartDate.Date).Days + 1;
    [NotMapped]
    public string ParticipantsNames => string.Join(", ", Participants.Select(c => c.Name));
    [NotMapped]
    public decimal TotalExpenses => Expenses.Sum(expense => expense.Amount);
    public CurrencyCode CurrencyCode { get; set; } = CurrencyCode.USD;
    public decimal PlannedBudget { get; set; }
}