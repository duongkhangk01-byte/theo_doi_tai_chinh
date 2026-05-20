namespace PersonalFinanceTracker.Models
{
    public class ExpenseTransaction : Transaction
    {
        public ExpenseTransaction(string id, string walletId, decimal amount, string category, string note, DateTime date)
            : base(id, walletId, amount, category, note, date)
        {
        }

        public override string GetTransactionType()
        {
            return "Chi tiêu";
        }

        public override void Apply(Wallet wallet)
        {
            wallet.Withdraw(Amount);
        }
    }
}
