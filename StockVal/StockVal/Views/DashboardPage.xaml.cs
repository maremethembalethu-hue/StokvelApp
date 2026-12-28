using StockVal.Data;
namespace StockVal.Views;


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

        decimal collected = paid.Where(c => c.Month == month).Sum(c => c.Amount);
        decimal expected = members.Count * Database.MonthlyAmount;

        BalanceLabel.Text = $"R{moneyIn - moneyOut:0.00}";
        MembersLabel.Text = $"{members.Count}";
        OwingLabel.Text = next == null ? "R0.00" : $"R{expected - collected:0.00}";
        NextLabel.Text = next?.Name ?? (members.Count == 0 ? "Add members" : "Cycle complete");
        ProgressText.Text = next == null ? "" : $"Month {month}: R{collected:0.00} of R{expected:0.00}";
        MonthBar.Progress = next == null ? 0 : (double)(collected / expected);
    }
}
