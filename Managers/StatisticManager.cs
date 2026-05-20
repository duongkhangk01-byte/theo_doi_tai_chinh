using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Managers
{
    public class StatisticManager
    {
        public decimal CalculateTotalIncome(List<Transaction> transactions)
        {
            return transactions.Where(t => t is IncomeTransaction).Sum(t => t.Amount);
        }

        public decimal CalculateTotalExpense(List<Transaction> transactions)
        {
            return transactions.Where(t => t is ExpenseTransaction).Sum(t => t.Amount);
        }

        public decimal CalculateMonthlyExpense(List<Transaction> transactions, int month, int year)
        {
            return transactions
                .Where(t => t is ExpenseTransaction && t.Date.Month == month && t.Date.Year == year)
                .Sum(t => t.Amount);
        }

        public decimal CalculateTotalBalance(List<Wallet> wallets)
        {
            return wallets.Sum(w => w.Balance);
        }
    }
}
