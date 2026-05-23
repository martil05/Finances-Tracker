using System.Xml.Linq;

namespace Finances_AppAndroitd_;

public partial class Add : ContentPage
{
	public Add()
	{
		InitializeComponent();
        BindingContext = this;
    }
    async void OnAccepter(object? sender, EventArgs e)
    {
        string description = DescriptionEntry.Text;

        if (string.IsNullOrWhiteSpace(description))
        {
            await DisplayAlert("Error", "Enter discraption", "Thanks");
            return;
        }

        if (!decimal.TryParse(AmountEntry.Text, out decimal amount))
        {
            await DisplayAlert("Error", "Enter amount", "Thanks");
            return;
        }

        if (!DateTime.TryParse(DateEntry.Text, out DateTime date))
        {
            await DisplayAlert("Error", "Enter date", "Thanks");
            return;
        }

        ExpenseTracker.GetInstance().Add(new Expense(description, amount, date));

        await DisplayAlert("Thanks", "Expense added", "Bye");

        DescriptionEntry.Text = "";
        AmountEntry.Text = "";
        DateEntry.Text = "";
    }
}