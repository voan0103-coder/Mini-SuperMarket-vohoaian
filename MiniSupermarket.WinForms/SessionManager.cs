using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    // Lớp tĩnh lưu trữ phiên làm việc (Token, Tài khoản & Vai trò) dùng chung cho toàn bộ các Form
    public static class SessionManager
    {
        // Lưu trữ JWT Token nhận từ Server sau khi đăng nhập thành công
        public static string JwtToken { get; set; } = string.Empty;

        // Lưu trữ vai trò người dùng (Admin / Cashier) để phân quyền giao diện
        public static string CurrentRole { get; set; } = string.Empty;

        // Lưu trữ tên tài khoản đang đăng nhập
        public static string CurrentUsername { get; set; } = string.Empty;

        // Xóa sạch thông tin phiên làm việc khi đăng xuất
        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
            CurrentUsername = string.Empty;
        }
    }

    // Lớp dịch vụ hỗ trợ gọi API đăng nhập, gắn Bearer Token và xử lý thông báo lỗi HTTP
    public static class ApiClientService
    {
        public static readonly Uri ApiBaseAddress = new Uri("https://localhost:7246/api/");

        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = ApiBaseAddress,
            Timeout = TimeSpan.FromSeconds(15)
        };

        // Tạo HttpClient đã cấu hình BaseAddress, Timeout và đính kèm Bearer Token
        public static HttpClient CreateAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = ApiBaseAddress,
                Timeout = TimeSpan.FromSeconds(15)
            };

            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }

            return client;
        }

        // Hàm gọi API đăng nhập lấy Token
        public static async Task<bool> LoginAsync(string username, string password)
        {
            var loginObj = new { Username = username, Password = password };
            var response = await _client.PostAsJsonAsync("auth/login", loginObj);

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);
                SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                SessionManager.CurrentUsername = username;
                return true;
            }
            return false;
        }

        // Hàm gọi API lấy dữ liệu có gắn kèm Bearer Token bảo mật
        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            using var client = CreateAuthenticatedClient();
            var response = await client.GetAsync(endpoint);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            throw new Exception(await GetFriendlyErrorMessageAsync(response, "Lỗi khi gọi dữ liệu từ Server."));
        }

        // Trích xuất thông báo lỗi tiếng Việt dễ hiểu từ mã trạng thái HTTP và nội dung JSON trả về
        public static async Task<string> GetFriendlyErrorMessageAsync(HttpResponseMessage response, string defaultMessage)
        {
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return "Phiên đăng nhập đã hết hạn hoặc chưa được xác thực (401). Vui lòng đăng nhập lại!";
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return "Bạn không có quyền thực hiện thao tác này (403 Forbidden)!";
            }

            string rawContent = await response.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(rawContent))
            {
                try
                {
                    using var doc = JsonDocument.Parse(rawContent);
                    var root = doc.RootElement;

                    if (root.TryGetProperty("message", out var msgProp) && msgProp.ValueKind == JsonValueKind.String)
                    {
                        string? msg = msgProp.GetString();
                        if (!string.IsNullOrWhiteSpace(msg))
                        {
                            return msg;
                        }
                    }

                    // Đọc danh sách lỗi Validation (Data Annotations) từ ASP.NET Core ValidationProblemDetails
                    if (root.TryGetProperty("errors", out var errorsProp) && errorsProp.ValueKind == JsonValueKind.Object)
                    {
                        var sb = new StringBuilder();
                        foreach (var field in errorsProp.EnumerateObject())
                        {
                            if (field.Value.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var err in field.Value.EnumerateArray())
                                {
                                    string? errMsg = err.GetString();
                                    if (!string.IsNullOrWhiteSpace(errMsg))
                                    {
                                        sb.AppendLine("- " + errMsg);
                                    }
                                }
                            }
                        }

                        if (sb.Length > 0)
                        {
                            return "Dữ liệu không hợp lệ:\n" + sb.ToString().TrimEnd();
                        }
                    }
                }
                catch
                {
                    // Bỏ qua nếu nội dung trả về không phải JSON
                }
            }

            return response.StatusCode switch
            {
                HttpStatusCode.BadRequest => defaultMessage + " (Dữ liệu đầu vào không hợp lệ - 400).",
                HttpStatusCode.NotFound => "Không tìm thấy dữ liệu yêu cầu (404).",
                HttpStatusCode.Conflict => "Dữ liệu bị trùng lặp trên hệ thống (409).",
                _ => $"{defaultMessage} (Mã lỗi: {(int)response.StatusCode})"
            };
        }
    }
}
