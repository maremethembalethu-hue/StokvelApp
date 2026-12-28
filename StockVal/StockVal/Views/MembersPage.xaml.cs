using StockVal.Data;
using StockVal.Models;
namespace StockVal.Views;

//using StockVal.Models;
//namespace StockVal.Data;

public partial class MembersPage : ContentPage
{
    List<Member> members = new();
    public MembersPage() => InitializeComponent();

    protected override async void OnAppearing() { base.OnAppearing(); await Refresh(); }

    async Task Refresh()
    {
        members = await Database.Members();
        MemberPicker.ItemsSource = members.Select(m => m.Name).ToList();
        BindableLayout.SetItemsSource(List, members.Select(m =>
            new Row(m.Name[..1].ToUpper(), m.Name, m.Phone, $"#{m.Turn}")).ToList());
    }

    async Task<bool> Locked()
    {
        if (!await Database.CycleStarted()) return false;
        await DisplayAlertAsync("Locked", "The cycle has started, so members cannot change.", "OK");
        return true;
    }

    async void OnAdd(object? sender, EventArgs e)
    {
        string name = NameEntry.Text?.Trim() ?? "";
        if (name == "" || await Locked()) return;
        NameEntry.Text = "";   // clear first so a double tap cannot add twice
        var db = await Database.Open();
        await db.InsertAsync(new Member
        {
            Name = name,
            Phone = PhoneEntry.Text ?? "",
            Joined = DateTime.Today,
            Turn = members.Count + 1
        });
        PhoneEntry.Text = "";
        await Refresh();
    }

    async void OnMoveUp(object? sender, EventArgs e)
    {
        int i = MemberPicker.SelectedIndex;
        if (i <= 0 || await Locked()) return;
        // swap the turn numbers of this member and the one above
        (members[i].Turn, members[i - 1].Turn) = (members[i - 1].Turn, members[i].Turn);
        var db = await Database.Open();
        await db.UpdateAsync(members[i]);
        await db.UpdateAsync(members[i - 1]);
        await Refresh();
    }

    async void OnRemove(object? sender, EventArgs e)
    {
        int i = MemberPicker.SelectedIndex;
        if (i < 0 || await Locked()) return;
        var gone = members[i];
        if (!await DisplayAlertAsync("Remove", $"Remove {gone.Name}?", "Yes", "No")) return;
        var db = await Database.Open();
        await db.DeleteAsync(gone);
        foreach (var m in members.Where(m => m.Turn > gone.Turn))
        {
            m.Turn--;          // close the gap in the order
            await db.UpdateAsync(m);
        }
        await Refresh();
    }
}
