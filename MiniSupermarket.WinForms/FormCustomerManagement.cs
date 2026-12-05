
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        // =========================
        // 1. KẾT NỐI API CÓ JWT
        // =========================
        private HttpClient GetAuthenticatedClient()
        {
            if (!SessionManager.IsLoggedIn)
            {
                throw new Exception("Bạn chưa đăng nhập!");
            }

            HttpClient client = new HttpClient();

            client.BaseAddress =
                new Uri("https://localhost:7162/api/");

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    SessionManager.JwtToken
                );

            return client;
        }

        // =========================
        // 2. KHAI BÁO ĐIỀU KHIỂN
        // =========================
        private DataGridView dgvCustomers;

        private TextBox txtId, txtName, txtPhone;
        private TextBox txtAddress, txtPoints, txtRank, txtSearch;

        private Button btnLoad, btnAdd, btnUpdate;
        private Button btnDelete, btnSearch, btnClear;

        public FormCustomerManagement()
        {
            CreateInterface();

            this.Load += FormCustomerManagement_Load;
        }

        // =========================
        // 3. TẠO GIAO DIỆN
        // =========================
        private void CreateInterface()
        {
            this.Text = "Quản lý khách hàng - MiniSupermarket";
            this.Size = new Size(1000, 730);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label title = new Label
            {
                Text = "QUẢN LÝ KHÁCH HÀNG",
                Font = new Font("Arial", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(390, 25)
            };

            Controls.Add(title);

            AddLabel("Mã khách hàng:", 60, 90);
            txtId = AddTextBox(210, 85, 280);
            txtId.ReadOnly = true;

            AddLabel("Tên khách hàng:", 60, 140);
            txtName = AddTextBox(210, 135, 280);

            AddLabel("Số điện thoại:", 60, 190);
            txtPhone = AddTextBox(210, 185, 280);

            AddLabel("Địa chỉ:", 60, 240);
            txtAddress = AddTextBox(210, 235, 280);

            AddLabel("Điểm tích lũy:", 550, 90);
            txtPoints = AddTextBox(700, 85, 210);
            txtPoints.Text = "0";

            AddLabel("Hạng thành viên:", 550, 140);
            txtRank = AddTextBox(700, 135, 210);
            txtRank.Text = "Chuẩn";

            btnLoad = AddButton("Tải danh sách", 60, 300);
            btnAdd = AddButton("Thêm", 220, 300);
            btnUpdate = AddButton("Cập nhật", 350, 300);
            btnDelete = AddButton("Xóa", 490, 300);
            btnClear = AddButton("Làm mới", 620, 300);

            AddLabel("Tìm kiếm:", 60, 370);
            txtSearch = AddTextBox(210, 365, 400);
            btnSearch = AddButton("Tìm kiếm", 650, 360);

            Label lblList = new Label
            {
                Text = "DANH SÁCH KHÁCH HÀNG",
                AutoSize = true,
                Location = new Point(60, 425)
            };

            Controls.Add(lblList);

            dgvCustomers = new DataGridView
            {
                Location = new Point(60, 460),
                Size = new Size(850, 200),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoGenerateColumns = true,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill
            };

            Controls.Add(dgvCustomers);

            // Gắn sự kiện cho các nút
            btnLoad.Click += async (s, e) =>
                await LoadCustomers();

            btnAdd.Click += async (s, e) =>
                await AddCustomer();

            btnUpdate.Click += async (s, e) =>
                await UpdateCustomer();

            btnDelete.Click += async (s, e) =>
                await DeleteCustomer();

            btnSearch.Click += async (s, e) =>
                await SearchCustomers();

            btnClear.Click += (s, e) =>
                ClearInputs();

            Button btnBack = new Button
            {
                Text = "← Trang chủ",
                Location = new Point(760, 300),
                Size = new Size(140, 38)
            };

            btnBack.Click += (s, e) =>
            {
                this.Close();
            };

            Controls.Add(btnBack);

            dgvCustomers.CellClick += DgvCustomers_CellClick;
        }

        private void AddLabel(string text, int x, int y)
        {
            Label lbl = new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(140, 25)
            };

            Controls.Add(lbl);
        }

        private TextBox AddTextBox(int x, int y, int width)
        {
            TextBox txt = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 25)
            };

            Controls.Add(txt);

            return txt;
        }

        private Button AddButton(string text, int x, int y)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(120, 38)
            };

            Controls.Add(btn);

            return btn;
        }



        // =========================
        // 4. KIỂM TRA QUYỀN
        // =========================
        private async void FormCustomerManagement_Load(
            object sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            this.Text =
                "Quản lý Khách hàng - Quyền hiện tại: "
                + SessionManager.CurrentRole;

            await LoadCustomers();
        }

        // =========================
        // 5. TẢI DANH SÁCH KHÁCH HÀNG
        // =========================
        private async Task LoadCustomers()
        {
            try
            {
                using (HttpClient client = GetAuthenticatedClient())
                {
                    var customers =
                        await client.GetFromJsonAsync<List<CustomerDto>>(
                            "customers");

                    dgvCustomers.DataSource =
                        customers ?? new List<CustomerDto>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không tải được danh sách khách hàng!\n"
                    + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================
        // 6. THÊM KHÁCH HÀNG
        // =========================
        private async Task AddCustomer()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên và số điện thoại!");
                return;
            }

            if (!int.TryParse(txtPoints.Text, out int points) ||
                points < 0)
            {
                MessageBox.Show(
                    "Điểm tích lũy phải là số nguyên không âm!");
                return;
            }

            CustomerDto customer = new CustomerDto
            {
                CustomerName = txtName.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank =
                    string.IsNullOrWhiteSpace(txtRank.Text)
                        ? "Chuẩn"
                        : txtRank.Text.Trim()
            };

            try
            {
                using (HttpClient client = GetAuthenticatedClient())
                {
                    HttpResponseMessage response =
                        await client.PostAsJsonAsync(
                            "customers", customer);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(
                            "Thêm khách hàng thành công!");

                        ClearInputs();
                        await LoadCustomers();
                    }
                    else
                    {
                        string error =
                            await GetErrorMessage(response);

                        MessageBox.Show(
                            error,
                            "Không thể thêm khách hàng",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối API: " + ex.Message);
            }
        }

        // =========================
        // 7. CẬP NHẬT KHÁCH HÀNG
        // =========================
        private async Task UpdateCustomer()
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần cập nhật!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên và số điện thoại!");
                return;
            }

            if (!int.TryParse(txtPoints.Text, out int points) ||
                points < 0)
            {
                MessageBox.Show(
                    "Điểm tích lũy phải là số nguyên không âm!");
                return;
            }

            CustomerDto customer = new CustomerDto
            {
                CustomerName = txtName.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank =
                    string.IsNullOrWhiteSpace(txtRank.Text)
                        ? "Chuẩn"
                        : txtRank.Text.Trim()
            };

            try
            {
                using (HttpClient client = GetAuthenticatedClient())
                {
                    HttpResponseMessage response =
                        await client.PutAsJsonAsync(
                            "customers/" + id, customer);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(
                            "Cập nhật khách hàng thành công!");

                        ClearInputs();
                        await LoadCustomers();
                    }
                    else
                    {
                        string error =
                            await GetErrorMessage(response);

                        MessageBox.Show(
                            error,
                            "Không thể cập nhật",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối API: " + ex.Message);
            }
        }

        // =========================
        // 8. XÓA KHÁCH HÀNG
        // =========================
        private async Task DeleteCustomer()
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show(
                    "Chỉ Admin mới có quyền xóa khách hàng!");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa khách hàng này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (HttpClient client = GetAuthenticatedClient())
                {
                    HttpResponseMessage response =
                        await client.DeleteAsync(
                            "customers/" + id);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(
                            "Xóa khách hàng thành công!");

                        ClearInputs();
                        await LoadCustomers();
                    }
                    else
                    {
                        string error =
                            await GetErrorMessage(response);

                        MessageBox.Show(error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối API: " + ex.Message);
            }
        }

        // =========================
        // 9. TÌM KIẾM KHÁCH HÀNG
        // =========================
        private async Task SearchCustomers()
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên hoặc số điện thoại!");
                return;
            }

            try
            {
                using (HttpClient client = GetAuthenticatedClient())
                {
                    string keyword =
                        Uri.EscapeDataString(txtSearch.Text.Trim());

                    var customers =
                        await client.GetFromJsonAsync<List<CustomerDto>>(
                            "customers/search?keyword=" + keyword);

                    dgvCustomers.DataSource =
                        customers ?? new List<CustomerDto>();

                    if (customers == null || customers.Count == 0)
                    {
                        MessageBox.Show(
                            "Không tìm thấy khách hàng phù hợp!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message);
            }
        }

        // =========================
        // 10. CHỌN KHÁCH HÀNG TRÊN BẢNG
        // =========================
        private void DgvCustomers_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvCustomers.Rows[e.RowIndex];

            txtId.Text =
                row.Cells["CustomerId"].Value?.ToString() ?? "";

            txtName.Text =
                row.Cells["CustomerName"].Value?.ToString() ?? "";

            txtPhone.Text =
                row.Cells["PhoneNumber"].Value?.ToString() ?? "";

            txtAddress.Text =
                row.Cells["Address"].Value?.ToString() ?? "";

            txtPoints.Text =
                row.Cells["RewardPoints"].Value?.ToString() ?? "0";

            txtRank.Text =
                row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
        }

        // =========================
        // 11. LÀM MỚI Ô NHẬP LIỆU
        // =========================
        private void ClearInputs()
        {
            txtId.Clear();
            txtName.Clear();
            txtPhone.Clear();
            txtAddress.Clear();

            txtPoints.Text = "0";
            txtRank.Text = "Chuẩn";
            txtSearch.Clear();

            dgvCustomers.ClearSelection();
        }

        // =========================
        // 12. ĐỌC THÔNG BÁO LỖI TỪ API
        // =========================
        private async Task<string> GetErrorMessage(
            HttpResponseMessage response)
        {
            string content =
                await response.Content.ReadAsStringAsync();

            try
            {
                using (JsonDocument doc =
                    JsonDocument.Parse(content))
                {
                    JsonElement message;

                    if (doc.RootElement.TryGetProperty(
                        "message", out message))
                    {
                        return message.GetString() ?? content;
                    }
                }
            }
            catch
            {
                // Nếu không phải JSON thì hiển thị nội dung gốc
            }

            return "Yêu cầu thất bại. Mã lỗi: "
                + (int)response.StatusCode
                + "\n" + content;
        }
    }

    // =========================
    // 13. DTO KHÁCH HÀNG
    // =========================
    public class CustomerDto
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = "";

        public string PhoneNumber { get; set; } = "";

        public string Address { get; set; } = "";

        public int RewardPoints { get; set; }

        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
