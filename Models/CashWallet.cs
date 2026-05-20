namespace PersonalFinanceTracker.Models
{
    public class CashWallet : Wallet
    {
        public CashWallet(string id, string name, decimal balance) : base(id, name, balance)
        {
        }

        public override string GetWalletType()
        {
            return "Tiền mặt";
        }
    }
}
