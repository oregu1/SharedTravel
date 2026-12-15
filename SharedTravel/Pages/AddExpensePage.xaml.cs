using SharedTravel.ViewModels;
using SharedTravel.Models;

namespace SharedTravel.Pages;

public partial class AddExpensePage : ContentPage
{
    public AddExpensePage()
    {
        InitializeComponent();
        BindingContext = new AddExpenseViewModel();
        
        // Init();
    }
    
    protected override async void OnAppearing() //  This method is called when the page appears on the screen. It loads categories from the database and handles any exceptions that may occur during the loading process.
    {
        base.OnAppearing();
        
        if (BindingContext is not AddExpenseViewModel viewModel)
            return;

        try
        {
            await viewModel.LoadCategoriesFromDbAsync();
        }
        catch (Exception e)
        {
            await DisplayAlertAsync(
                "Error",
                "Failed to load categories.",
                "OK");
        }
    }

    private void Init()
    {
        var header = new Label
        {
            Text = "New expense",
            FontSize = 24,
            FontAttributes = FontAttributes.Bold
        };
        
        //  Expense title
        var expenseTitle = new Entry
        {
            Placeholder = "Expense name"
        };
        expenseTitle.SetBinding(Entry.TextProperty,
            new Binding("Expense.Title", BindingMode.TwoWay));
        
        //  Expense category
        var categoryPicker = new Picker
        {
            Title = "Select category",
            ItemDisplayBinding = new Binding(nameof(Category.Type))
        };

        categoryPicker.SetBinding(
            Picker.ItemsSourceProperty,
            new Binding("Categories"));

        categoryPicker.SetBinding(
            Picker.SelectedItemProperty,
            new Binding("Expense.Category", mode: BindingMode.TwoWay));
        
        //  Paid by
        var paidByPicker = new Picker
        {
            Title = "Paid by",
            ItemDisplayBinding = new Binding(nameof(Participant.Name)),
        };
        
        paidByPicker.SetBinding(Picker.ItemsSourceProperty,
            new Binding("Trip.Participants"));
        paidByPicker.SetBinding(Picker.SelectedItemProperty,
            new Binding("Expense.PaidBy", mode: BindingMode.TwoWay));
        
        //  Parent container
        var layout = new VerticalStackLayout
        {
            Padding = new Thickness(16, 0),
            Children =
            {
                header,
                expenseTitle,
                categoryPicker,
                paidByPicker
            }
        };
        
        Content = layout;
    }
}