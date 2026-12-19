using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        public FormUserManagement()
        {
            InitializeComponent();
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;
            SetupUsersGrid();
        }

        private void SetupUsersGrid()
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Clear();

            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", HeaderText = "ID", Width = 50 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Username", DataPropertyName = "Username", HeaderText = "Tên đăng nhập", Width = 140 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "FullName", DataPropertyName = "FullName", HeaderText = "Họ và tên", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Role", DataPropertyName = "Role", HeaderText = "Vai trò", Width = 110 });
            dgvUsers.Columns.Add(new DataGridViewCheckBoxColumn { Name = "IsActive", DataPropertyName = "IsActive", HeaderText = "Hoạt động", Width = 85 });
        }

        private async void FormUserManagement_Load(object sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                List<UserDto> users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users");
                dgvUsers.DataSource = users ?? new List<UserDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                txtSelectedId.Text = row.Cells["Id"].Value?.ToString() ?? string.Empty;
                txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? string.Empty;
                txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? string.Empty;

                string role = row.Cells["Role"].Value?.ToString() ?? "Cashier";
                int idx = cboRole.Items.IndexOf(role);
                if (idx >= 0)
                {
                    cboRole.SelectedIndex = idx;
                }
            }
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Tên đăng nhập, Họ tên và Mật khẩu không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var newUser = new
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Role = cboRole.SelectedItem != null ? cboRole.SelectedItem.ToString() : "Cashier"
                };

                HttpResponseMessage res = await ApiClientService.Client.PostAsJsonAsync("users", newUser);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                    txtSelectedId.Clear();
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtFullName.Clear();
                }
                else
                {
                    string err = await ApiClientService.ReadErrorMessageAsync(res, "Không thể tạo tài khoản!");
                    MessageBox.Show(err, "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối API: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnResetPassword_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtSelectedId.Text, out id))
            {
                MessageBox.Show("Vui lòng chọn tài khoản trên bảng để đặt lại mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newPass = string.IsNullOrWhiteSpace(txtPassword.Text) ? "123456" : txtPassword.Text.Trim();
            if (MessageBox.Show("Đặt lại mật khẩu cho '" + txtUsername.Text + "' thành '" + newPass + "'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                HttpResponseMessage res = await ApiClientService.Client.PutAsJsonAsync(
                    "users/" + id + "/reset-password",
                    new { NewPassword = newPass }
                );

                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã đặt lại mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPassword.Clear();
                }
                else
                {
                    string err = await ApiClientService.ReadErrorMessageAsync(res, "Đặt lại mật khẩu thất bại!");
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối API: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnToggleLock_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtSelectedId.Text, out id))
            {
                MessageBox.Show("Vui lòng chọn tài khoản trên bảng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                HttpResponseMessage res = await ApiClientService.Client.PutAsync("users/" + id + "/toggle-lock", null);
                if (res.IsSuccessStatusCode)
                {
                    string msg = ApiClientService.ExtractErrorMessage(await res.Content.ReadAsStringAsync(), "Đã cập nhật trạng thái tài khoản!");
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                }
                else
                {
                    string err = await ApiClientService.ReadErrorMessageAsync(res, "Không thể khóa/mở khóa tài khoản!");
                    MessageBox.Show(err, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối API: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadUsersAsync();
        }
    }
}
