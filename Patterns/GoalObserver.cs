namespace PersonalFinanceTracker.Patterns
{
    public class GoalObserver : INotificationObserver
    {
        public void Update(string message)
        {
            if (message.Contains("mục tiêu", StringComparison.OrdinalIgnoreCase))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("[MỤC TIÊU TÀI CHÍNH] " + message);
                Console.ResetColor();
            }
        }
    }
}
