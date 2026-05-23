using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Finances_AppAndroitd_;

public partial class Show : ContentPage
{
    public ObservableCollection<Expense> Expenses
        => ExpenseTracker.GetInstance().GetExpenses();

    public Show()
    {
        InitializeComponent();
        BindingContext = this;
    }

    async void OnClearer(object? sender, EventArgs e)
    {
       ExpenseTracker.GetInstance().Delete();
    }
}