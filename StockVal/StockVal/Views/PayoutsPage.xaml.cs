using StockVal.Data;
using StockVal.Models;
namespace StockVal.Views;

public partial class PayoutsPage : ContentPage
{
    public PayoutsPage() => InitializeComponent();

    protected override async void OnAppearing() { base.OnAppearing(); await Refresh(); }

    async Task Refresh()
    {
        var members = await Database.Members();
        var payouts = await Database.Payouts();
        BindableLayout.SetItemsSource(Schedule, members.Select(m =>
        {
            var done = payouts.FirstOrDefault(p => p.MemberId == m.Id);
            return new Row($"{m.Turn}", m.Name,
                done == null ? "Waiting" : $"Paid on {done.Date:dd MMM}",
                done == null ? "" : $"R{done.Amount:0.00}");
        }).ToList());
    }

    async void OnPay(object? sender, EventArgs e)
    {
        var members = await Database.Members();
        int month = (await Database.Payouts()).Count + 1;
        var next = members.FirstOrDefault(m => m.Turn == month);
        if (next == null) return;

        decimal collected = (await Database.Contributions()).Where(c => c.Month == month).Sum(c => c.Amount);
        decimal expected = members.Count * Database.MonthlyAmount;
        // never assume people have paid: check the real money
        if (collected < expected)
        {
            await DisplayAlertAsync("Not yet", $"Only R{collected:0.00} of R{expected:0.00} collected.", "OK");
            return;
        }
        if (!await DisplayAlertAsync("Confirm", $"Paid R{collected:0.00} to {next.Name}?", "Yes", "No")) return;
        var db = await Database.Open();
        await db.InsertAsync(new Payout
        {
            Month = month,
            MemberId = next.Id,
            Amount = collected,
            Date = DateTime.Today
        });
        await Refresh();
    }
}
