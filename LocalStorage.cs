
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;

namespace kpr_portable
{
    public class LocalStorage
    {
        List<TableItem> TableList;
        string localPath = Path.Combine(FileSystem.Current.AppDataDirectory, "TableInfo");
        public void InitFiles()
        {
            if (!Directory.Exists(localPath))
                Directory.CreateDirectory(localPath);
            for (int i = 1; i <= 9; i++)
                createTable(new TableItem { tableName = $"Стол №{i}", numTable = i });
            createTable(new TableItem { tableName = "Бар", numTable = 0 });
        }
        private void createTable(TableItem item)
        {
            string path = Path.Combine(localPath, $"{item.tableName}.json");
            if (!File.Exists(path))
            {
                string json = JsonSerializer.Serialize(item);
                File.WriteAllText(path, json);
                Debug.WriteLine($"Создан: {path}");
            }
        }
        
        public void SaveFile(TableItem item)
        {
            try
            {
                string path = Path.Combine(localPath, $"{item.tableName}.json");
                if (File.Exists(path))
                {
                    string json = JsonSerializer.Serialize(item);
                    File.WriteAllText(path, json);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
        public async Task<T> LoadFile<T>(string info)
        {
            string path = Path.Combine(localPath, $"{info}.json");
            if (!File.Exists(path)) return default;

            string json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<T>(json);
        }
    }
}
