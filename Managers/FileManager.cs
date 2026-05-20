using System.Text.Json;

namespace PersonalFinanceTracker.Managers
{
    public sealed class FileManager
    {
        private static FileManager? _instance;
        private static readonly object _lock = new object();

        private FileManager()
        {
        }

        public static FileManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new FileManager();

                    return _instance;
                }
            }
        }

        public void SaveData(string filePath, FinanceDataDto data)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, json);
        }

        public FinanceDataDto? LoadData(string filePath)
        {
            if (!File.Exists(filePath))
                return null;

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<FinanceDataDto>(json);
        }
    }
}
