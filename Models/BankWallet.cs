namespace PersonalFinanceTracker.Models
{
    public class BankWallet : Wallet
    {
        public string BankName { get; private set; }

        public BankWallet(string id, string name, decimal balance, string bankName) : base(id, name, balance)
        {
            BankName = string.IsNullOrWhiteSpace(bankName) ? "Không rõ" : bankName;
        }

        public void ChangeBankName(string bankName)
        {
            if (!string.IsNullOrWhiteSpace(bankName))
                BankName = bankName;
        }

        public override string GetWalletType()
        {
            return "Tài khoản ngân hàng";
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | Ngân hàng: {BankName}";
        }
    }
}
