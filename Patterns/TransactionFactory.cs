using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Patterns
{
    public static class TransactionFactory
    {
        public static Transaction CreateTransaction(string type, string walletId, decimal amount, string category, string note)
        {
            string id = "GD" + DateTime.Now.Ticks;
            DateTime date = DateTime.Now;

            if (type.Equals("income", StringComparison.OrdinalIgnoreCase))
                return new IncomeTransaction(id, walletId, amount, category, note, date);

            if (type.Equals("expense", StringComparison.OrdinalIgnoreCase))
                return new ExpenseTransaction(id, walletId, amount, category, note, date);

            throw new ArgumentException("Loại giao dịch không hợp lệ.");
        }
    }
}
