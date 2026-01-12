using DemoTest_NguyenTienPhong.Models;
using System.Text.Json;

namespace DemoTest_NguyenTienPhong.Services
{
    public class FileService
    {
        private readonly string _filePath = "users.json";

        public List<User> ReadUsers()
        {
            if (!File.Exists(_filePath)) return new List<User>();
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }

        public void WriteUsers(List<User> users)
        {
            var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
    }
}
