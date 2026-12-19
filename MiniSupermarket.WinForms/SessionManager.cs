using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiniSupermarket.WinForms
{
    // Lưu thông tin phiên đăng nhập hiện tại
    public static class SessionManager
    {
        public static string JwtToken { get; set; } = string.Empty;

        public static string CurrentUsername { get; set; } = string.Empty;

        public static string CurrentFullName { get; set; } = string.Empty;

        public static string CurrentRole { get; set; } = string.Empty;

        // Kiểm tra trạng thái đăng nhập
        public static bool IsLoggedIn
        {
            get
            {
                return !string.IsNullOrEmpty(JwtToken);
            }
        }

        // Xóa sạch phiên làm việc khi đăng xuất
        public static void Logout()
        {
            JwtToken = string.Empty;
            CurrentUsername = string.Empty;
            CurrentFullName = string.Empty;
            CurrentRole = string.Empty;
            ApiClientService.ClearAuthorizationHeader();
        }
    }

    // Dịch vụ gọi RESTful API tập trung
    public static class ApiClientService
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7162/api/")
        };

        public static string LastErrorMessage { get; private set; } = string.Empty;

        // Thuộc tính Client tự động đính kèm JWT Token nếu đã đăng nhập
        public static HttpClient Client
        {
            get
            {
                SyncAuthorizationHeader();
                return _client;
            }
        }

        private static void SyncAuthorizationHeader()
        {
            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                _client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            else
            {
                _client.DefaultRequestHeaders.Authorization = null;
            }
        }

        public static void ClearAuthorizationHeader()
        {
            _client.DefaultRequestHeaders.Authorization = null;
        }

        // Đăng nhập và nhận JWT Token + thông tin tài khoản
        public static async Task<bool> LoginAsync(string username, string password)
        {
            LastErrorMessage = string.Empty;

            var loginObj = new
            {
                Username = username,
                Password = password
            };

            ClearAuthorizationHeader();

            HttpResponseMessage response = await _client.PostAsJsonAsync("auth/login", loginObj);
            string jsonString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                LastErrorMessage = ExtractErrorMessage(jsonString, "Sai tài khoản hoặc mật khẩu!");
                return false;
            }

            using (JsonDocument doc = JsonDocument.Parse(jsonString))
            {
                JsonElement root = doc.RootElement;

                SessionManager.JwtToken = GetJsonString(root, "token");
                SessionManager.CurrentUsername = GetJsonString(root, "username");
                SessionManager.CurrentFullName = GetJsonString(root, "fullName");
                SessionManager.CurrentRole = GetJsonString(root, "role");

                if (string.IsNullOrEmpty(SessionManager.CurrentUsername))
                {
                    SessionManager.CurrentUsername = username;
                }
            }

            SyncAuthorizationHeader();
            return !string.IsNullOrEmpty(SessionManager.JwtToken);
        }

        // Tạo / lấy HttpClient có gắn Bearer Token
        public static HttpClient GetAuthenticatedClient()
        {
            if (!SessionManager.IsLoggedIn)
            {
                throw new Exception("Bạn chưa đăng nhập hệ thống!");
            }

            SyncAuthorizationHeader();
            return _client;
        }

        // Đọc thông báo lỗi từ JSON trả về của API
        public static string ExtractErrorMessage(string content, string fallback)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return fallback;
            }

            try
            {
                using (JsonDocument doc = JsonDocument.Parse(content))
                {
                    JsonElement msg;
                    if (doc.RootElement.TryGetProperty("message", out msg) && msg.ValueKind == JsonValueKind.String)
                    {
                        return msg.GetString() ?? fallback;
                    }
                    if (doc.RootElement.TryGetProperty("title", out msg) && msg.ValueKind == JsonValueKind.String)
                    {
                        return msg.GetString() ?? fallback;
                    }
                }
            }
            catch
            {
                // Giữ nguyên nội dung lỗi nếu không phải JSON
            }

            return content;
        }

        public static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response, string fallback)
        {
            string content = await response.Content.ReadAsStringAsync();
            return ExtractErrorMessage(content, fallback + " (HTTP " + (int)response.StatusCode + ")");
        }

        // Gọi API lấy dữ liệu có xác thực JWT
        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            if (!SessionManager.IsLoggedIn)
            {
                throw new Exception("Bạn chưa đăng nhập!");
            }

            HttpClient client = GetAuthenticatedClient();
            HttpResponseMessage response = await client.GetAsync(endpoint);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new Exception("Phiên làm việc hết hạn hoặc bạn chưa được xác thực!");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                throw new Exception("Bạn không có quyền thực hiện thao tác này!");
            }

            throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
        }

        private static string GetJsonString(JsonElement root, string propertyName)
        {
            JsonElement elem;
            if (root.TryGetProperty(propertyName, out elem) && elem.ValueKind == JsonValueKind.String)
            {
                return elem.GetString() ?? string.Empty;
            }
            return string.Empty;
        }
    }
}
