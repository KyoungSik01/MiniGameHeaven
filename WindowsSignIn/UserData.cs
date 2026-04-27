using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace WindowsSignIn
{
    public class UserData
    {
        public string Id { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public static class UserDataManager
    {
        private const int RANGE = 95;
        private const int START = 32;
        private const int SHIFT = 948;

        private static string filePath = "users.json";

        public static List<UserData> Users = new List<UserData>();

        public static void LoadUsers()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                Users = JsonConvert.DeserializeObject<List<UserData>>(json) ?? new List<UserData>();
            }
        }

        public static void SaveUsers()
        {
            string json = JsonConvert.SerializeObject(Users, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        public static string Encrypt(string data)
        {
            char[] chars = data.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                //암호화 방식(아스키 코드 기준, (현재 번호 - 시작번호 + 밀기) % 전체범위 + 시작번호)
                chars[i] = (char)((((chars[i] - START) + SHIFT) % RANGE) + START);
            }

            return new string(chars);
        }
    }
}
