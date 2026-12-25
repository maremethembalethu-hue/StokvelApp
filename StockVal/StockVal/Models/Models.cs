using SQLite;

namespace StockVal.Models
{
    public class Member
    {
        [PrimaryKey, AutoIncrement] public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
        public DateTime Joined { get; set; }
        public int Turn { get; set; }   // 1 = gets paid first
    }


    public class Contribution   // money coming IN
    {
        [PrimaryKey, AutoIncrement] public int Id { get; set; }
        public int MemberId { get; set; }
        public int Month { get; set; }  // month 1, 2, 3... of the cycle
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
    }

    public class Payout         // money going OUT
    {
        [PrimaryKey] public int Month { get; set; }  // only one payout per month
        public int MemberId { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
    }
}
