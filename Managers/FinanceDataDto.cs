namespace PersonalFinanceTracker.Managers
{
    public class FinanceDataDto
    {
        public List<WalletDto> Wallets { get; set; } = new List<WalletDto>();
        public List<TransactionDto> Transactions { get; set; } = new List<TransactionDto>();
        public List<TransferDto> Transfers { get; set; } = new List<TransferDto>();
        public decimal BudgetLimit { get; set; }
        public string GoalName { get; set; } = "";
        public decimal GoalTarget { get; set; }
    }

    public class WalletDto
    {
        public string Type { get; set; } = "";
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public decimal Balance { get; set; }
        public string BankName { get; set; } = "";
    }

    public class TransactionDto
    {
        public string Type { get; set; } = "";
        public string Id { get; set; } = "";
        public string WalletId { get; set; } = "";
        public decimal Amount { get; set; }
        public string Category { get; set; } = "";
        public string Note { get; set; } = "";
        public DateTime Date { get; set; }
    }

    public class TransferDto
    {
        public string Id { get; set; } = "";
        public string FromWalletId { get; set; } = "";
        public string ToWalletId { get; set; } = "";
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Note { get; set; } = "";
    }
}
