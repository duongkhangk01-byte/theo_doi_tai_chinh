namespace PersonalFinanceTracker.Models
{
    public class TransferRecord
    {
        public string Id { get; private set; }
        public string FromWalletId { get; private set; }
        public string ToWalletId { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime Date { get; private set; }
        public string Note { get; private set; }

        public TransferRecord(string id, string fromWalletId, string toWalletId, decimal amount, DateTime date, string note)
        {
            Id = id;
            FromWalletId = fromWalletId;
            ToWalletId = toWalletId;
            Amount = amount;
            Date = date;
            Note = note ?? "";
        }

        public string GetInfo()
        {
            return $"{Id} | {Date:dd/MM/yyyy} | Từ {FromWalletId} sang {ToWalletId} | {Amount:N0} VND | {Note}";
        }
    }
}
