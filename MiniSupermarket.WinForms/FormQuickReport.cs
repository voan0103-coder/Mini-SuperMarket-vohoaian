using System.Globalization;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
            dtpReportDate.Value = DateTime.Today;
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e)
        {
            if (!string.Equals(SessionManager.CurrentRole?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnRunReport.Enabled = false;
                dtpReportDate.Enabled = false;
                MessageBox.Show(
                    "Chỉ tài khoản Admin mới có quyền xem Báo cáo doanh thu!",
                    "Truy cập bị từ chối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                return;
            }

            await LoadReportAsync();
        }

        private async void btnRunReport_Click(object? sender, EventArgs e)
        {
            if (!string.Equals(SessionManager.CurrentRole?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Chỉ tài khoản Admin mới có quyền xem Báo cáo doanh thu!",
                    "Truy cập bị từ chối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                return;
            }

            await LoadReportAsync();
        }

        private async Task LoadReportAsync()
        {
            string dateParam = dtpReportDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            lblReportStatus.Text = $"Đang tải báo cáo ngày {dtpReportDate.Value:dd/MM/yyyy}...";

            try
            {
                btnRunReport.Enabled = false;
                using var client = ApiClientService.CreateAuthenticatedClient();
                var response = await client.GetAsync($"orders/quick-report?date={dateParam}");

                if (response.IsSuccessStatusCode)
                {
                    string jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonString);
                    var root = doc.RootElement;

                    int totalOrders = GetIntProperty(root, "totalOrders", "orderCount");
                    decimal totalRevenue = GetDecimalProperty(root, "totalRevenue", "revenue");
                    string bestSellerDisplay = ExtractBestSellerDisplay(root);

                    lblTotalOrders.Text = totalOrders.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"));
                    lblTotalRevenue.Text = string.Format(CultureInfo.GetCultureInfo("vi-VN"), "{0:N0} đ", totalRevenue);
                    lblBestSeller.Text = bestSellerDisplay;
                    lblReportStatus.Text = $"Cập nhật ngày {dtpReportDate.Value:dd/MM/yyyy} lúc {DateTime.Now:HH:mm:ss}";
                }
                else
                {
                    string err = await ApiClientService.GetFriendlyErrorMessageAsync(response, "Không thể tải báo cáo doanh thu!");
                    lblReportStatus.Text = "Tải báo cáo thất bại.";
                    MessageBox.Show(err, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (HttpRequestException)
            {
                lblReportStatus.Text = "Lỗi kết nối Backend API.";
                MessageBox.Show(
                    "Không thể kết nối đến Backend API (https://localhost:7246). Vui lòng kiểm tra Server!",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                lblReportStatus.Text = "Có lỗi khi xử lý dữ liệu báo cáo.";
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRunReport.Enabled = true;
            }
        }

        private static bool TryGetPropertyIgnoreCase(JsonElement element, string propertyName, out JsonElement value)
        {
            if (element.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in element.EnumerateObject())
                {
                    if (string.Equals(prop.Name, propertyName, StringComparison.OrdinalIgnoreCase))
                    {
                        value = prop.Value;
                        return true;
                    }
                }
            }

            value = default;
            return false;
        }

        private static int GetIntProperty(JsonElement root, params string[] candidateNames)
        {
            foreach (string name in candidateNames)
            {
                if (TryGetPropertyIgnoreCase(root, name, out var prop) && prop.ValueKind == JsonValueKind.Number && prop.TryGetInt32(out int val))
                {
                    return val;
                }
            }
            return 0;
        }

        private static decimal GetDecimalProperty(JsonElement root, params string[] candidateNames)
        {
            foreach (string name in candidateNames)
            {
                if (TryGetPropertyIgnoreCase(root, name, out var prop) && prop.ValueKind == JsonValueKind.Number && prop.TryGetDecimal(out decimal val))
                {
                    return val;
                }
            }
            return 0m;
        }

        private static string ExtractBestSellerDisplay(JsonElement root)
        {
            string[] candidates = { "bestSeller", "bestSellingProduct", "bestSellerProduct", "topProduct", "bestSellerName" };

            foreach (string name in candidates)
            {
                if (!TryGetPropertyIgnoreCase(root, name, out var prop))
                {
                    continue;
                }

                if (prop.ValueKind == JsonValueKind.String)
                {
                    string? text = prop.GetString();
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        int qty = GetIntProperty(root, "bestSellerQuantity", "bestSellingQuantity", "topProductQuantity", "quantitySold");
                        return qty > 0 ? $"{text} ({qty} sp)" : text;
                    }
                }
                else if (prop.ValueKind == JsonValueKind.Object)
                {
                    string? productName = null;
                    if (TryGetPropertyIgnoreCase(prop, "productName", out var nameProp) && nameProp.ValueKind == JsonValueKind.String)
                    {
                        productName = nameProp.GetString();
                    }
                    else if (TryGetPropertyIgnoreCase(prop, "name", out var altNameProp) && altNameProp.ValueKind == JsonValueKind.String)
                    {
                        productName = altNameProp.GetString();
                    }

                    if (!string.IsNullOrWhiteSpace(productName))
                    {
                        int qty = GetIntProperty(prop, "totalQuantity", "quantitySold", "quantity");
                        return qty > 0 ? $"{productName} ({qty} sp)" : productName;
                    }
                }
            }

            return "Chưa có dữ liệu";
        }
    }
}
