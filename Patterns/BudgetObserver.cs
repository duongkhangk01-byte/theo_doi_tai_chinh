namespace PersonalFinanceTracker.Patterns
{
    public class BudgetObserver : INotificationObserver
    {
        public void Update(string message)
        {
            if (message.Contains("ngân sách", StringComparison.OrdinalIgnoreCase))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[CẢNH BÁO NGÂN SÁCH] " + message);
                Console.ResetColor();
            }
        }
    }
}
