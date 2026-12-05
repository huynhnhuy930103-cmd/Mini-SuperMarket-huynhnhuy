
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiniSupermarket.WinForms
{
    // Lưu thông tin phiên đăng nhập
    public static class SessionManager
    {
        public static string JwtToken { get; set; } = string.Empty;

        public static string CurrentRole { get; set; } = string.Empty;

        // Kiểm tra trạng thái đăng nhập
        public static bool IsLoggedIn
        {
            get
            {
                return !string.IsNullOrEmpty(JwtToken);
            }
        }

        // Đăng xuất
        public static void Logout()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
        }
    }

    // Dịch vụ gọi API
    public static class ApiClientService
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7162/api/")
        };

        // Đăng nhập và nhận JWT Token
        public static async Task<bool> LoginAsync(string username, string password)
        {
            var loginObj = new
            {
                Username = username,
                Password = password
            };

            var response = await _client.PostAsJsonAsync(
                "auth/login",
                loginObj
            );

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            string jsonString = await response.Content.ReadAsStringAsync();

            using (JsonDocument doc = JsonDocument.Parse(jsonString))
            {
                JsonElement root = doc.RootElement;

                SessionManager.JwtToken =
                    root.GetProperty("token").GetString() ?? string.Empty;

                SessionManager.CurrentRole =
                    root.GetProperty("role").GetString() ?? string.Empty;
            }

            return !string.IsNullOrEmpty(SessionManager.JwtToken);
        }

        // Tạo HttpClient có gắn Bearer Token
        public static HttpClient GetAuthenticatedClient()
        {
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    SessionManager.JwtToken
                );

            return _client;
        }

        // Gọi API lấy dữ liệu có xác thực JWT
        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            if (!SessionManager.IsLoggedIn)
            {
                throw new Exception("Bạn chưa đăng nhập!");
            }

            HttpClient client = GetAuthenticatedClient();

            var response = await client.GetAsync(endpoint);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new Exception(
                    "Phiên làm việc hết hạn hoặc bạn chưa được xác thực!"
                );
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                throw new Exception(
                    "Bạn không có quyền thực hiện thao tác này!"
                );
            }

            throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
        }
    }
}
