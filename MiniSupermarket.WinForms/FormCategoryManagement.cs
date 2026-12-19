using System;
using System.Drawing;
using System.Windows.Forms;
using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        private DataGridView dgvCategories;

        private TextBox txtId;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtKeyword;

        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnBack;

        // Lấy HttpClient đã gắn JWT Token
        private HttpClient GetAuthenticatedClient()
        {
            if (!SessionManager.IsLoggedIn)
            {
                throw new Exception("Bạn chưa đăng nhập hệ thống!");
            }

            return ApiClientService.GetAuthenticatedClient();
        }

        public FormCategoryManagement()
        {
            CreateInterface();
            this.Load += FormCategoryManagement_Load;
        }

        // Kiểm tra quyền và tự động tải dữ liệu khi mở form
        private async void FormCategoryManagement_Load(object sender, EventArgs e)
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

            this.Text = "Quản lý danh mục - Quyền hiện tại: " + SessionManager.CurrentRole;

            if (SessionManager.IsLoggedIn)
            {
                try
                {
                    await LoadCategoriesWithoutMessage();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không tải được danh sách!\n" + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        // Tạo giao diện responsive đồng bộ với FormMainShell
        private void CreateInterface()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.Text = "Quản lý danh mục - MiniSupermarket";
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
                Text = "Tìm theo tên danh mục:",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Margin = new Padding(0, 8, 10, 0),
                UseMnemonic = false
            };

            txtKeyword = new TextBox
            {
                Name = "txtKeyword",
                Font = new Font("Segoe UI", 10F),
                Width = 300,
                Margin = new Padding(0, 5, 14, 0)
            };

            btnSearch = CreateStyledButton("Tìm kiếm", "btnSearch", Color.FromArgb(41, 100, 180));
            btnSearch.Dock = DockStyle.None;
            btnSearch.Size = new Size(115, 32);
            btnSearch.Margin = new Padding(0, 3, 10, 0);

            Button btnShowAll = CreateStyledButton("Tất cả", "btnShowAll", Color.FromArgb(100, 116, 139));
            btnShowAll.Dock = DockStyle.None;
            btnShowAll.Size = new Size(95, 32);
            btnShowAll.Margin = new Padding(0, 3, 10, 0);
            btnShowAll.Click += async (s, e) =>
            {
                txtKeyword.Clear();
                await LoadCategoriesWithoutMessage();
            };

            btnBack = CreateStyledButton("← Trang chủ", "btnBack", Color.FromArgb(51, 65, 85));
            btnBack.Dock = DockStyle.None;
            btnBack.Size = new Size(120, 32);
            btnBack.Margin = new Padding(0, 3, 0, 0);
            btnBack.Click += (s, e) => this.Close();

            searchFlow.Controls.Add(lblSearch);
            searchFlow.Controls.Add(txtKeyword);
            searchFlow.Controls.Add(btnSearch);
            searchFlow.Controls.Add(btnShowAll);
            searchFlow.Controls.Add(btnBack);
            panelSearchBar.Controls.Add(searchFlow);

            // Bố cục 2 cột: Bảng (66%) - Chi tiết (34%)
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

            // Cột trái: Danh sách danh mục
            Panel panelGrid = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 6, 0),
                Padding = new Padding(12)
            };

            Label lblList = new Label
            {
                Text = "DANH SÁCH DANH MỤC NHÓM HÀNG",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 30, 48),
                UseMnemonic = false
            };

            dgvCategories = new DataGridView
            {
                Name = "dgvCategories",
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoGenerateColumns = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                MultiSelect = false,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 34,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                Font = new Font("Segoe UI", 9.5F)
            };
            dgvCategories.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvCategories.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvCategories.RowTemplate.Height = 30;

            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CategoryId",
                DataPropertyName = "CategoryId",
                HeaderText = "Mã DM",
                Width = 75,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CategoryName",
                DataPropertyName = "CategoryName",
                HeaderText = "Tên danh mục",
                Width = 220
            });
            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Description",
                DataPropertyName = "Description",
                HeaderText = "Mô tả",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            panelGrid.Controls.Add(dgvCategories);
            panelGrid.Controls.Add(lblList);

            // Cột phải: Chi tiết & thao tác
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

            Label lblDetailTitle = new Label
            {
                Text = "CHI TIẾT DANH MỤC",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 30, 48),
                UseMnemonic = false
            };

            Label lblId = CreateFieldLabel("Mã danh mục:");
            txtId = new TextBox
            {
                Name = "txtId",
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 10F),
                ReadOnly = true
            };

            Label lblName = CreateFieldLabel("Tên danh mục:");
            txtCategoryName = new TextBox
            {
                Name = "txtCategoryName",
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 10F)
            };

            Label lblDesc = CreateFieldLabel("Mô tả:");
            txtDescription = new TextBox
            {
                Name = "txtDescription",
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 10F),
                Multiline = true,
                Height = 96,
                ScrollBars = ScrollBars.Vertical
            };

            TableLayoutPanel btnRow1 = CreateButtonRow(
                btnLoad = CreateStyledButton("Tải danh sách", "btnLoad", Color.FromArgb(51, 65, 85)),
                btnAdd = CreateStyledButton("Thêm mới", "btnAdd", Color.FromArgb(22, 163, 74))
            );
            TableLayoutPanel btnRow2 = CreateButtonRow(
                btnUpdate = CreateStyledButton("Cập nhật", "btnUpdate", Color.FromArgb(41, 100, 180)),
                btnDelete = CreateStyledButton("Xóa", "btnDelete", Color.FromArgb(220, 38, 38))
            );

            Button btnClear = CreateStyledButton("Làm mới ô nhập", "btnClear", Color.FromArgb(100, 116, 139));
            btnClear.Dock = DockStyle.Top;
            btnClear.Height = 36;
            btnClear.Click += (s, e) => ClearInputs();

            // Thêm theo thứ tự ngược vì DockStyle.Top xếp phần tử mới lên trên cùng
            detailsBody.Controls.Add(btnClear);
            detailsBody.Controls.Add(CreateSpacer(8));
            detailsBody.Controls.Add(btnRow2);
            detailsBody.Controls.Add(CreateSpacer(8));
            detailsBody.Controls.Add(btnRow1);
            detailsBody.Controls.Add(CreateSpacer(18));
            detailsBody.Controls.Add(txtDescription);
            detailsBody.Controls.Add(lblDesc);
            detailsBody.Controls.Add(CreateSpacer(10));
            detailsBody.Controls.Add(txtCategoryName);
            detailsBody.Controls.Add(lblName);
            detailsBody.Controls.Add(CreateSpacer(10));
            detailsBody.Controls.Add(txtId);
            detailsBody.Controls.Add(lblId);
            detailsBody.Controls.Add(CreateSpacer(8));
            detailsBody.Controls.Add(lblDetailTitle);

            panelDetails.Controls.Add(detailsBody);

            contentLayout.Controls.Add(panelGrid, 0, 0);
            contentLayout.Controls.Add(panelDetails, 1, 0);

            this.Controls.Add(contentLayout);
            this.Controls.Add(panelSearchBar);

            // Gắn sự kiện
            btnLoad.Click += btnLoad_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            dgvCategories.CellClick += dgvCategories_CellClick;
        }

        private Label CreateFieldLabel(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI", 9.5F),
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };
        }

        private Button CreateStyledButton(string text, string name, Color bgColor)
        {
            Button btn = new Button
            {
                Text = text,
                Name = name,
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

        // Kiểm tra lỗi phản hồi từ API
        private async Task CheckResponse(HttpResponseMessage response)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                SessionManager.Logout();
                throw new Exception("Bạn chưa đăng nhập hoặc phiên đăng nhập đã hết hạn!");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                throw new Exception("Bạn không có quyền thực hiện chức năng này!");
            }

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new Exception("API trả về lỗi: " + error);
            }
        }

        // 1. TẢI DANH SÁCH
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCategories();
        }

        private async Task LoadCategories()
        {
            try
            {
                btnLoad.Enabled = false;
                await LoadCategoriesWithoutMessage();
                MessageBox.Show("Tải danh sách danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách!\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLoad.Enabled = true;
            }
        }

        // 2. THÊM DANH MỤC
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!");
                txtCategoryName.Focus();
                return;
            }

            try
            {
                HttpClient client = GetAuthenticatedClient();
                Category newCategory = new Category
                {
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                HttpResponseMessage response = await client.PostAsJsonAsync("categories", newCategory);
                await CheckResponse(response);

                MessageBox.Show("Thêm danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                await LoadCategoriesWithoutMessage();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thêm danh mục thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. CẬP NHẬT DANH MỤC
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtId.Text, out id))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần cập nhật!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên danh mục!");
                return;
            }

            try
            {
                HttpClient client = GetAuthenticatedClient();
                Category updateCategory = new Category
                {
                    CategoryId = id,
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                HttpResponseMessage response = await client.PutAsJsonAsync("categories/" + id, updateCategory);
                await CheckResponse(response);

                MessageBox.Show("Cập nhật danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                await LoadCategoriesWithoutMessage();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cập nhật thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. XÓA DANH MỤC
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Chỉ Admin mới có quyền xóa danh mục!");
                return;
            }

            int id;
            if (!int.TryParse(txtId.Text, out id))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa!");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa danh mục này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                HttpClient client = GetAuthenticatedClient();
                HttpResponseMessage response = await client.DeleteAsync("categories/" + id);
                await CheckResponse(response);

                MessageBox.Show("Xóa danh mục thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                await LoadCategoriesWithoutMessage();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xóa thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 5. TÌM KIẾM DANH MỤC
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKeyword.Text))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!");
                txtKeyword.Focus();
                return;
            }

            try
            {
                HttpClient client = GetAuthenticatedClient();
                string keyword = Uri.EscapeDataString(txtKeyword.Text.Trim());
                HttpResponseMessage response = await client.GetAsync("categories/search?keyword=" + keyword);
                await CheckResponse(response);

                List<Category> result = await response.Content.ReadFromJsonAsync<List<Category>>();
                dgvCategories.DataSource = null;
                dgvCategories.DataSource = result;

                MessageBox.Show("Tìm kiếm hoàn tất! Tìm thấy " + (result == null ? 0 : result.Count) + " danh mục.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tìm kiếm thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadCategoriesWithoutMessage()
        {
            HttpClient client = GetAuthenticatedClient();
            HttpResponseMessage response = await client.GetAsync("categories");
            await CheckResponse(response);

            List<Category> categories = await response.Content.ReadFromJsonAsync<List<Category>>();
            dgvCategories.DataSource = null;
            dgvCategories.DataSource = categories;
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
            dgvCategories.ClearSelection();
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                txtId.Text = row.Cells["CategoryId"].Value == null ? "" : row.Cells["CategoryId"].Value.ToString();
                txtCategoryName.Text = row.Cells["CategoryName"].Value == null ? "" : row.Cells["CategoryName"].Value.ToString();
                txtDescription.Text = row.Cells["Description"].Value == null ? "" : row.Cells["Description"].Value.ToString();
            }
        }
    }

    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
    }
}
