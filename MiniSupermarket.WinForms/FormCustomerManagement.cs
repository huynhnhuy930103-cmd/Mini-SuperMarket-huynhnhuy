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
        private HttpClient GetAuthenticatedClient()
        {
            if (!SessionManager.IsLoggedIn)
            {
                throw new Exception("Bạn chưa đăng nhập!");
            }

            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7162/api/");
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            return client;
        }

        private DataGridView dgvCustomers;
        private TextBox txtId, txtName, txtPhone;
        private TextBox txtAddress, txtPoints, txtRank, txtSearch;
        private Button btnLoad, btnAdd, btnUpdate;
        private Button btnDelete, btnSearch, btnClear;
        private Button btnBack;

        public FormCustomerManagement()
        {
            CreateInterface();
            this.Load += FormCustomerManagement_Load;
        }

        private void CreateInterface()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.Text = "Quản lý khách hàng - MiniSupermarket";
            this.ClientSize = new Size(1026, 636);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 245, 247);
            this.Font = new Font("Segoe UI", 9.5F);

            // Thanh tìm kiếm phía trên
            Panel panelSearchBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.White,
                Padding = new Padding(12, 10, 12, 10)
            };

            FlowLayoutPanel searchFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            Label lblSearch = new Label
            {
                Text = "Tìm tên / SĐT khách hàng:",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Margin = new Padding(0, 8, 10, 0),
                UseMnemonic = false
            };

            txtSearch = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Width = 280,
                Margin = new Padding(0, 5, 14, 0)
            };

            btnSearch = CreateStyledButton("Tìm kiếm", Color.FromArgb(41, 100, 180));
            btnSearch.Dock = DockStyle.None;
            btnSearch.Size = new Size(115, 32);
            btnSearch.Margin = new Padding(0, 3, 10, 0);

            Button btnShowAll = CreateStyledButton("Tất cả", Color.FromArgb(100, 116, 139));
            btnShowAll.Dock = DockStyle.None;
            btnShowAll.Size = new Size(95, 32);
            btnShowAll.Margin = new Padding(0, 3, 10, 0);
            btnShowAll.Click += async (s, e) =>
            {
                txtSearch.Clear();
                await LoadCustomers();
            };

            btnBack = CreateStyledButton("← Trang chủ", Color.FromArgb(51, 65, 85));
            btnBack.Dock = DockStyle.None;
            btnBack.Size = new Size(120, 32);
            btnBack.Margin = new Padding(0, 3, 0, 0);
            btnBack.Click += (s, e) => this.Close();

            searchFlow.Controls.Add(lblSearch);
            searchFlow.Controls.Add(txtSearch);
            searchFlow.Controls.Add(btnSearch);
            searchFlow.Controls.Add(btnShowAll);
            searchFlow.Controls.Add(btnBack);
            panelSearchBar.Controls.Add(searchFlow);

            // Bố cục 2 cột: Danh sách (66%) - Chi tiết (34%)
            TableLayoutPanel contentLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 10, 0, 0)
            };
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Cột trái: Bảng khách hàng
            Panel panelGrid = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 6, 0),
                Padding = new Padding(12)
            };

            Label lblList = new Label
            {
                Text = "DANH SÁCH KHÁCH HÀNG THÂN THIẾT",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 30, 48),
                UseMnemonic = false
            };

            dgvCustomers = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                AutoGenerateColumns = false,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 34,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                Font = new Font("Segoe UI", 9.5F)
            };
            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvCustomers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvCustomers.RowTemplate.Height = 30;

            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "CustomerId", DataPropertyName = "CustomerId", HeaderText = "ID", Width = 46, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "CustomerName", DataPropertyName = "CustomerName", HeaderText = "Tên khách hàng", Width = 145 });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "PhoneNumber", DataPropertyName = "PhoneNumber", HeaderText = "SĐT", Width = 100 });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Address", DataPropertyName = "Address", HeaderText = "Địa chỉ", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "RewardPoints", DataPropertyName = "RewardPoints", HeaderText = "Điểm", Width = 60, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "MembershipRank", DataPropertyName = "MembershipRank", HeaderText = "Hạng", Width = 86, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });

            panelGrid.Controls.Add(dgvCustomers);
            panelGrid.Controls.Add(lblList);

            // Cột phải: Chi tiết khách hàng
            Panel panelDetails = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(6, 0, 0, 0),
                Padding = new Padding(16)
            };

            Panel detailsBody = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true
            };

            Label lblTitle = new Label
            {
                Text = "THÔNG TIN KHÁCH HÀNG",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 30, 48),
                UseMnemonic = false
            };

            Label lblId = CreateFieldLabel("Mã khách hàng:");
            txtId = new TextBox { Dock = DockStyle.Top, Font = new Font("Segoe UI", 10F), ReadOnly = true };

            Label lblName = CreateFieldLabel("Tên khách hàng:");
            txtName = new TextBox { Dock = DockStyle.Top, Font = new Font("Segoe UI", 10F) };

            Label lblPhone = CreateFieldLabel("Số điện thoại:");
            txtPhone = new TextBox { Dock = DockStyle.Top, Font = new Font("Segoe UI", 10F) };

            Label lblAddress = CreateFieldLabel("Địa chỉ:");
            txtAddress = new TextBox { Dock = DockStyle.Top, Font = new Font("Segoe UI", 10F) };

            // 2 cột nhỏ cho Điểm & Hạng
            TableLayoutPanel pointsRankLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                ColumnCount = 2,
                RowCount = 2
            };
            pointsRankLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            pointsRankLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            pointsRankLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            pointsRankLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Label lblPoints = CreateFieldLabel("Điểm tích lũy:");
            lblPoints.Dock = DockStyle.Fill;
            Label lblRank = CreateFieldLabel("Hạng thành viên:");
            lblRank.Dock = DockStyle.Fill;
            lblRank.Margin = new Padding(6, 0, 0, 0);

            txtPoints = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), Text = "0", Margin = new Padding(0, 0, 4, 0) };
            txtRank = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F), Text = "Chuẩn", Margin = new Padding(4, 0, 0, 0) };

            pointsRankLayout.Controls.Add(lblPoints, 0, 0);
            pointsRankLayout.Controls.Add(lblRank, 1, 0);
            pointsRankLayout.Controls.Add(txtPoints, 0, 1);
            pointsRankLayout.Controls.Add(txtRank, 1, 1);

            TableLayoutPanel btnRow1 = CreateButtonRow(
                btnLoad = CreateStyledButton("Tải danh sách", Color.FromArgb(51, 65, 85)),
                btnClear = CreateStyledButton("Làm mới", Color.FromArgb(100, 116, 139))
            );
            TableLayoutPanel btnRow2 = CreateButtonRow(
                btnAdd = CreateStyledButton("Thêm mới", Color.FromArgb(22, 163, 74)),
                btnUpdate = CreateStyledButton("Cập nhật", Color.FromArgb(41, 100, 180))
            );

            btnDelete = CreateStyledButton("Xóa khách hàng", Color.FromArgb(220, 38, 38));
            btnDelete.Dock = DockStyle.Top;
            btnDelete.Height = 38;

            detailsBody.Controls.Add(btnDelete);
            detailsBody.Controls.Add(CreateSpacer(8));
            detailsBody.Controls.Add(btnRow2);
            detailsBody.Controls.Add(CreateSpacer(8));
            detailsBody.Controls.Add(btnRow1);
            detailsBody.Controls.Add(CreateSpacer(14));
            detailsBody.Controls.Add(pointsRankLayout);
            detailsBody.Controls.Add(CreateSpacer(8));
            detailsBody.Controls.Add(txtAddress);
            detailsBody.Controls.Add(lblAddress);
            detailsBody.Controls.Add(CreateSpacer(8));
            detailsBody.Controls.Add(txtPhone);
            detailsBody.Controls.Add(lblPhone);
            detailsBody.Controls.Add(CreateSpacer(8));
            detailsBody.Controls.Add(txtName);
            detailsBody.Controls.Add(lblName);
            detailsBody.Controls.Add(CreateSpacer(8));
            detailsBody.Controls.Add(txtId);
            detailsBody.Controls.Add(lblId);
            detailsBody.Controls.Add(CreateSpacer(6));
            detailsBody.Controls.Add(lblTitle);

            panelDetails.Controls.Add(detailsBody);

            contentLayout.Controls.Add(panelGrid, 0, 0);
            contentLayout.Controls.Add(panelDetails, 1, 0);

            this.Controls.Add(contentLayout);
            this.Controls.Add(panelSearchBar);

            btnLoad.Click += async (s, e) => await LoadCustomers();
            btnAdd.Click += async (s, e) => await AddCustomer();
            btnUpdate.Click += async (s, e) => await UpdateCustomer();
            btnDelete.Click += async (s, e) => await DeleteCustomer();
            btnSearch.Click += async (s, e) => await SearchCustomers();
            btnClear.Click += (s, e) => ClearInputs();
            dgvCustomers.CellClick += DgvCustomers_CellClick;
        }

        private Label CreateFieldLabel(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 9.5F),
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };
        }

        private Button CreateStyledButton(string text, Color bgColor)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                BackColor = bgColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private TableLayoutPanel CreateButtonRow(Button left, Button right)
        {
            left.Margin = new Padding(0, 0, 4, 0);
            right.Margin = new Padding(4, 0, 0, 0);

            TableLayoutPanel row = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 38,
                ColumnCount = 2,
                RowCount = 1
            };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            row.Controls.Add(left, 0, 0);
            row.Controls.Add(right, 1, 0);
            return row;
        }

        private Panel CreateSpacer(int height)
        {
            return new Panel { Dock = DockStyle.Top, Height = height };
        }

        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.BackColor = Color.FromArgb(148, 163, 184);
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            if (!this.TopLevel && btnBack != null)
            {
                btnBack.Visible = false;
            }

            this.Text = "Quản lý Khách hàng - Quyền hiện tại: " + SessionManager.CurrentRole;
            await LoadCustomers();
        }

        private async Task LoadCustomers()
        {
            try
            {
                using (HttpClient client = GetAuthenticatedClient())
                {
                    var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers");
                    dgvCustomers.DataSource = customers ?? new List<CustomerDto>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách khách hàng!\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task AddCustomer()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Vui lòng nhập tên và số điện thoại!");
                return;
            }

            if (!int.TryParse(txtPoints.Text, out int points) || points < 0)
            {
                MessageBox.Show("Điểm tích lũy phải là số nguyên không âm!");
                return;
            }

            CustomerDto customer = new CustomerDto
            {
                CustomerName = txtName.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(txtRank.Text) ? "Chuẩn" : txtRank.Text.Trim()
            };

            try
            {
                using (HttpClient client = GetAuthenticatedClient())
                {
                    HttpResponseMessage response = await client.PostAsJsonAsync("customers", customer);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        await LoadCustomers();
                    }
                    else
                    {
                        string error = await GetErrorMessage(response);
                        MessageBox.Show(error, "Không thể thêm khách hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối API: " + ex.Message);
            }
        }

        private async Task UpdateCustomer()
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần cập nhật!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Vui lòng nhập tên và số điện thoại!");
                return;
            }

            if (!int.TryParse(txtPoints.Text, out int points) || points < 0)
            {
                MessageBox.Show("Điểm tích lũy phải là số nguyên không âm!");
                return;
            }

            CustomerDto customer = new CustomerDto
            {
                CustomerName = txtName.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(txtRank.Text) ? "Chuẩn" : txtRank.Text.Trim()
            };

            try
            {
                using (HttpClient client = GetAuthenticatedClient())
                {
                    HttpResponseMessage response = await client.PutAsJsonAsync("customers/" + id, customer);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        await LoadCustomers();
                    }
                    else
                    {
                        string error = await GetErrorMessage(response);
                        MessageBox.Show(error, "Không thể cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối API: " + ex.Message);
            }
        }

        private async Task DeleteCustomer()
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Chỉ Admin mới có quyền xóa khách hàng!");
                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa khách hàng này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes) return;

            try
            {
                using (HttpClient client = GetAuthenticatedClient())
                {
                    HttpResponseMessage response = await client.DeleteAsync("customers/" + id);
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        await LoadCustomers();
                    }
                    else
                    {
                        string error = await GetErrorMessage(response);
                        MessageBox.Show(error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối API: " + ex.Message);
            }
        }

        private async Task SearchCustomers()
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Vui lòng nhập tên hoặc số điện thoại!");
                return;
            }

            try
            {
                using (HttpClient client = GetAuthenticatedClient())
                {
                    string keyword = Uri.EscapeDataString(txtSearch.Text.Trim());
                    var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers/search?keyword=" + keyword);
                    dgvCustomers.DataSource = customers ?? new List<CustomerDto>();

                    if (customers == null || customers.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy khách hàng phù hợp!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void DgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
            txtId.Text = row.Cells["CustomerId"].Value?.ToString() ?? "";
            txtName.Text = row.Cells["CustomerName"].Value?.ToString() ?? "";
            txtPhone.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
            txtPoints.Text = row.Cells["RewardPoints"].Value?.ToString() ?? "0";
            txtRank.Text = row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
        }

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

        private async Task<string> GetErrorMessage(HttpResponseMessage response)
        {
            string content = await response.Content.ReadAsStringAsync();
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(content))
                {
                    JsonElement message;
                    if (doc.RootElement.TryGetProperty("message", out message))
                    {
                        return message.GetString() ?? content;
                    }
                }
            }
            catch { }

            return "Yêu cầu thất bại. Mã lỗi: " + (int)response.StatusCode + "\n" + content;
        }
    }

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
