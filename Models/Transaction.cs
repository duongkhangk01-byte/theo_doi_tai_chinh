namespace PersonalFinanceTracker.Models
{
    public abstract class Transaction
    {
        public string Id { get; private set; }
        public string WalletId { get; private set; }
        public decimal Amount { get; private set; }
        public string Category { get; private set; }
        public string Note { get; private set; }
        public DateTime Date { get; private set; }

        protected Transaction(string id, string walletId, decimal amount, string category, string note, DateTime date)
        {
            Id = id;
            WalletId = walletId;
            Amount = amount;
            Category = string.IsNullOrWhiteSpace(category) ? "Khác" : category;
            Note = note ?? "";
            Date = date;
        }

        public abstract string GetTransactionType();
        public abstract void Apply(Wallet wallet);

        public virtual string GetInfo()
        {
            return $"{Id} | {Date:dd/MM/yyyy} | {GetTransactionType()} | Ví: {WalletId} | {Amount:N0} VND | {Category} | {Note}";
        }
    }
}
