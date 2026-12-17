using CommunityToolkit.Mvvm.ComponentModel;
namespace SharedTravel.Models;

public partial class ExpenseShare : ObservableObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [ObservableProperty]
    private decimal _amount;   // сколько этот человек "потребил"

    public Guid ExpenseId { get; set; }
    public Expense? Expense { get; set; }

    public Guid ParticipantId { get; set; }
    public Participant? Participant { get; set; }
}