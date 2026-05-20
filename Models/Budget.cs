namespace PersonalFinanceTracker.Models
{
    public class Budget
    {
        public decimal MonthlyLimit { get; private set; }

        public Budget(decimal monthlyLimit)
        {
            SetLimit(monthlyLimit);
        }

        public void SetLimit(decimal monthlyLimit)
        {
            if (monthlyLimit < 0) throw new ArgumentException("Ngân sách không được âm.");
            MonthlyLimit = monthlyLimit;
        }

        public bool IsOverBudget(decimal monthlyExpense)
        {
            return MonthlyLimit > 0 && monthlyExpense > MonthlyLimit;
        }
    }
}
