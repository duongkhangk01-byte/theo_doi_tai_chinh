namespace PersonalFinanceTracker.Managers
{
    public static class InputHelper
    {
        public static int ReadInt(string message, int min, int max)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;

                Console.WriteLine($"Vui lòng nhập số từ {min} đến {max}.");
            }
        }

        public static decimal ReadDecimal(string message, decimal min = 0)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (decimal.TryParse(input, out decimal value) && value >= min)
                    return value;

                Console.WriteLine($"Vui lòng nhập số hợp lệ và >= {min}.");
            }
        }

        public static string ReadString(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Không được để trống.");
            }
        }
    }
}
