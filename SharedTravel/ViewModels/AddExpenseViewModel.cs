using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using CommunityToolkit.Mvvm.ComponentModel;
using SharedTravel.Models;
using SharedTravel.Data;

namespace SharedTravel.ViewModels;

public partial class AddExpenseViewModel : ObservableObject, IQueryAttributable
{
    [ObservableProperty] private Trip? _trip;
    public ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();

    public Expense Expense { get; } = new Expense();
    
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Trip", out var value) && value is Trip trip)
        {
            Trip = trip;
            
            Expense.TripId = trip.Id;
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
}