namespace PersonalFinanceTracker.Models
{
    public class FinancialGoal
    {
        public string Name { get; private set; }
        public decimal TargetAmount { get; private set; }

        public FinancialGoal(string name, decimal targetAmount)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Mục tiêu tiết kiệm" : name;
            if (targetAmount <= 0) throw new ArgumentException("Số tiền mục tiêu phải lớn hơn 0.");
            TargetAmount = targetAmount;
        }

        public bool IsAchieved(decimal currentBalance)
        {
            return currentBalance >= TargetAmount;
        }

        public decimal GetProgressPercent(decimal currentBalance)
        {
            if (TargetAmount <= 0) return 0;
            decimal percent = currentBalance / TargetAmount * 100;
            return percent > 100 ? 100 : percent;
        }
    }
}
