using System.Runtime.Intrinsics.Arm;
using System.Text.Json;

namespace LibraryManagementSystem
{
    internal static class SaveSystem
    {
        private static readonly JsonSerializerOptions options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            IncludeFields = true
        };

        private static string CreateAppDataFolder()
        {
            string baseFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appDataFolder = Path.Combine(baseFolder, "LibraryManagementSystem");
            Directory.CreateDirectory(appDataFolder);
            return appDataFolder;
        }

        internal static void SaveData<T>(string fileName, T data)
        {
            if (data == null) return;

            string appDataFolder = CreateAppDataFolder();
            string fullPath = Path.Combine(appDataFolder, fileName + ".json");

            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(fullPath, json);
        }

        internal static void LoadData<T>(string fileName, ref T? outPutSaver) where T : class
        {
            string appDataFolder = CreateAppDataFolder();
            string fullPath = Path.Combine(appDataFolder, fileName + ".json");

            if (File.Exists(fullPath))
            {
                string json = File.ReadAllText(fullPath);
                outPutSaver = JsonSerializer.Deserialize<T>(json, options);
            }
        }
    }
}
