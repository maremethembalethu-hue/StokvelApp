using StockVal.Data;
namespace StockValApp.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage() => InitializeComponent();

    // Runs every time you open this screen, so the numbers are fresh
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var members = await Database.Members();
        var paid = await Database.Contributions();
        var payouts = await Database.Payouts();

        decimal moneyIn = paid.Sum(c => c.Amount);
        decimal moneyOut = payouts.Sum(p => p.Amount);
        int month = payouts.Count + 1;   // the month we are busy with
        var next = members.FirstOrDefault(m => m.Turn == month);

        string text = $"Money in the pot: R{moneyIn - moneyOut:0.00}\nMembers: {members.Count}\n";
        if (next != null)
        {
            decimal collected = paid.Where(c => c.Month == month).Sum(c => c.Amount);
            decimal owing = members.Count * Database.MonthlyAmount - collected;
            text += $"Month {month} collected: R{collected:0.00}\nStill owing: R{owing:0.00}\nNext payout: {next.Name}";
        }
        else if (members.Count > 0) text += "Everyone has been paid. Cycle complete!";
        else text += "Start by adding members.";
        SummaryLabel.Text = text;
    }
}
