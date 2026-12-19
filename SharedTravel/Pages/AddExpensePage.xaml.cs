using SharedTravel.ViewModels;
using SharedTravel.Models;
using SharedTravel.Converters;

namespace SharedTravel.Pages;

public partial class AddExpensePage : ContentPage
{
    public AddExpensePage()
    {
        InitializeComponent();
        BindingContext = new AddExpenseViewModel();
        
        // Init();
    }

    #region EVENTS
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

    private void OnAmountTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(e.NewTextValue) &&
            BindingContext is AddExpenseViewModel viewModel)
        {
            viewModel.ClearAmount();
        }
    }
    #endregion
    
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
        
        // Expense amount
        var amountEntry = new Entry
        {
            Placeholder = "Amount",
            Keyboard = Keyboard.Numeric
        };

        amountEntry.SetBinding(
            Entry.TextProperty,
            new Binding(
                "Expense.Amount",
                mode: BindingMode.TwoWay,
                stringFormat: "{0:0.##;-0.##;''}"));
        amountEntry.TextChanged += OnAmountTextChanged;
        
        //  Split
        var splitPicker = new Picker
        {
            Title = "Split",
            ItemDisplayBinding = new Binding(
                ".",
                converter: new EnumDescriptionConverter())
        };
        splitPicker.SetBinding(Picker.ItemsSourceProperty, new Binding("SplitTypes"));
        splitPicker.SetBinding(Picker.SelectedItemProperty, new Binding("Expense.SplitType", BindingMode.TwoWay));

        var sharesLayout = new VerticalStackLayout
        {
            Margin = new Thickness(0,16,0,0),
            Spacing = 8
        };
        sharesLayout.SetBinding(
            VisualElement.IsVisibleProperty,
            "IsSplitEnabled");
        sharesLayout.SetBinding(
            BindableLayout.ItemsSourceProperty,
            "Expense.Shares");
        BindableLayout.SetItemTemplate(
            sharesLayout,
            new DataTemplate(() =>
            {
                var nameLabel = new Label
                {
                    VerticalOptions = LayoutOptions.Center,
                    LineBreakMode = LineBreakMode.WordWrap
                };

                nameLabel.SetBinding(
                    Label.TextProperty,
                    "Participant.Name");

                var shareEntry = new Entry
                {
                    Keyboard = Keyboard.Numeric,
                    HorizontalTextAlignment = TextAlignment.End
                };

                shareEntry.SetBinding(
                    Entry.TextProperty,
                    new Binding("Amount", mode: BindingMode.TwoWay));

                var row = new Grid
                {
                    ColumnSpacing = 12,
                    ColumnDefinitions =
                    {
                        new ColumnDefinition { Width = GridLength.Star },
                        new ColumnDefinition { Width = new GridLength(120) }
                    }
                };

                row.Add(nameLabel, column: 0);
                row.Add(shareEntry, column: 1);

                return row;
            }));
        
        var splitCheckBox = new CheckBox();

        splitCheckBox.SetBinding(
            CheckBox.IsCheckedProperty,
            new Binding(
                "IsSplitEnabled",
                mode: BindingMode.TwoWay));

        var splitHeader = new HorizontalStackLayout
        {
            Spacing = 8,
            Children =
            {
                splitCheckBox,
                new Label
                {
                    Text = "Split",
                    VerticalOptions = LayoutOptions.Center
                }
            }
        };

        splitPicker.SetBinding(
            Picker.IsEnabledProperty,
            "IsSplitEnabled");
        
        //  Parent container
        var layout = new VerticalStackLayout
        {
            Padding = new Thickness(16, 0),
            Children =
            {
                header,
                expenseTitle,
                categoryPicker,
                paidByPicker,
                amountEntry,
                splitHeader,
                splitPicker,
                sharesLayout
            }
        };
        
        Content = layout;
    }
}
