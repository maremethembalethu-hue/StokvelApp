
using StockVal.Data;
using StockVal.Models;
using System.Globalization;

namespace StockVal.Views;

public partial class PaymentsPage : ContentPage
{
    List<Member> members = new();

    public PaymentsPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Refresh();
    }

    async Task Refresh()
    {
        members = await Database.Members();

        MemberPicker.ItemsSource = members
            .Select(m => m.Name)
            .ToList();

        MonthPicker.ItemsSource = Enumerable.Range(1, members.Count)
            .Select(n => $"Month {n}")
            .ToList();

        var all = await Database.Contributions();

        HistoryLabel.Text = string.Join("\n",
            all.OrderByDescending(c => c.Id).Select(c =>
                $"{c.Date:dd MMM}: " +
                $"{members.FirstOrDefault(m => m.Id == c.MemberId)?.Name} " +
                $"paid R{c.Amount:0.00} (month {c.Month})"));
    }

    async void OnSave(object? sender, EventArgs e)
    {
        // Accept both 250.50 and 250,50
        string typed = (AmountEntry.Text ?? "").Replace(',', '.');

        if (MemberPicker.SelectedIndex < 0 ||
            MonthPicker.SelectedIndex < 0 ||
            !decimal.TryParse(
                typed,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal amount) ||
            amount <= 0)
        {
            await DisplayAlertAsync(
                "Check",
                "Choose a member, a month and an amount.",
                "OK");

            return;
        }

        var member = members[MemberPicker.SelectedIndex];
        int month = MonthPicker.SelectedIndex + 1;

        decimal already = (await Database.Contributions())
            .Where(c => c.MemberId == member.Id && c.Month == month)
            .Sum(c => c.Amount);

        decimal owing = Database.MonthlyAmount - already;

        // Partial payments are allowed
        if (amount > owing)
        {
            await DisplayAlertAsync(
                "Too much",
                $"{member.Name} only owes R{owing:0.00} for month {month}.",
                "OK");

            return;
        }

        var db = await Database.Open();

        await db.InsertAsync(new Contribution
        {
            MemberId = member.Id,
            Month = month,
            Amount = amount,
            Date = DateTime.Today
        });

        AmountEntry.Text = "";

        await Refresh();
    }
}
