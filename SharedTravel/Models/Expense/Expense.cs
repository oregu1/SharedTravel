using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using SharedTravel.Models.Helpers;

namespace SharedTravel.Models;

public partial class Expense : ObservableObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    [ObservableProperty]
    private decimal _amount;
    public DateTime Date { get; set; } = DateTime.Now;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SplitTypeName))]
    private SplitType _splitType;        // как делили (для отображения и редактирования)
    [NotMapped]
    public string SplitTypeName => SplitType.GetDescription();
    
    public Guid TripId { get; set; }
    public Trip? Trip { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public Guid PaidByParticipantId { get; set; }   // кто платил
    [ForeignKey(nameof(PaidByParticipantId))] // Для связи PaidBy используй внешний ключ PaidByParticipantId. nameof(PaidByParticipantId) возвращает строку "PaidByParticipantId"
    private Participant? _paidBy;

    [ForeignKey(nameof(PaidByParticipantId))]
    public Participant? PaidBy
    {
        get => _paidBy;
        set => SetProperty(ref _paidBy, value);
    }

    public ObservableCollection<ExpenseShare> Shares { get; set; } = new ObservableCollection<ExpenseShare>();
}