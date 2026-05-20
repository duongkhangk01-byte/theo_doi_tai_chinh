namespace PersonalFinanceTracker.Models
{
    public class IncomeTransaction : Transaction
    {
        public IncomeTransaction(string id, string walletId, decimal amount, string category, string note, DateTime date)
            : base(id, walletId, amount, category, note, date)
        {
        }

        public override string GetTransactionType()
        {
            return "Thu nhập";
        }

        public override void Apply(Wallet wallet)
        {
            wallet.Deposit(Amount);
        }
    }
}
