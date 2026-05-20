namespace PersonalFinanceTracker.Models
{
    public abstract class Wallet
    {
        public string Id { get; private set; }
        public string Name { get; private set; }
        public decimal Balance { get; private set; }

        protected Wallet(string id, string name, decimal balance)
        {
            Id = id;
            Name = name;
            Balance = balance;
        }

        public void Rename(string newName)
        {
            if (!string.IsNullOrWhiteSpace(newName))
                Name = newName;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Số tiền nạp phải lớn hơn 0.");
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Số tiền rút phải lớn hơn 0.");
            if (amount > Balance) throw new InvalidOperationException("Số dư ví không đủ.");
            Balance -= amount;
        }

        public void UpdateBalance(decimal newBalance)
        {
            if (newBalance < 0) throw new ArgumentException("Số dư không được âm.");
            Balance = newBalance;
        }

        public abstract string GetWalletType();

        public virtual string GetInfo()
        {
            return $"{Id} | {Name} | {GetWalletType()} | Số dư: {Balance:N0} VND";
        }
    }
}
