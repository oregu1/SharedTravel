using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using CommunityToolkit.Mvvm.ComponentModel;
using SharedTravel.Models;
using SharedTravel.Data;

namespace SharedTravel.ViewModels;

public partial class AddExpenseViewModel : ObservableObject, IQueryAttributable
{
    [ObservableProperty] private Trip? _trip;
    [ObservableProperty] private bool _isSplitEnabled;
    public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

    public Expense Expense { get; } = new Expense();
    public List<SplitType> SplitTypes { get; } = Enum.GetValues<SplitType>().ToList();
    
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Trip", out var value) && value is Trip trip)
        {
            Trip = trip;
            
            Expense.TripId = trip.Id;
            
            //  Clear expense shares
            Expense.Shares.Clear();

            //  Create expense share for each participant
            foreach (var participant in trip.Participants)
            {
                Expense.Shares.Add(new ExpenseShare
                {
                    ExpenseId = Expense.Id,
                    ParticipantId = participant.Id,
                    Participant = participant
                });
            }
        }
    }
    
    public async Task LoadCategoriesFromDbAsync()
    {
        using var dbContext = new AppDbContext();
        //  Get categories from the database, ordered by Type, and load them into the Categories collection
        var categories = await dbContext.Categories
            .AsNoTracking()
            .OrderBy(category => category.Type)
            .ToListAsync();
        
        Categories.Clear();
        
        foreach (var category in categories)
        {
            Categories.Add(category);
        }
    }

    private void RecalculateEqualShares()
    {
        if (!IsSplitEnabled ||
            Expense.SplitType != SplitType.Equally ||
            Expense.Shares.Count == 0)
        {
            return;
        }
    }
}