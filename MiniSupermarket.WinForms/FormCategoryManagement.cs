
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

        // Kiểm tra quyền khi mở form
        private void FormCategoryManagement_Load(object sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            this.Text =
                "Quản lý danh mục - Quyền hiện tại: "
                + SessionManager.CurrentRole;
        }

        // Tạo giao diện
        private void CreateInterface()
        {
            this.Text = "Quản lý danh mục - MiniSupermarket";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Tiêu đề
            Label lblTitle = new Label();
            lblTitle.Text = "QUẢN LÝ DANH MỤC";
            lblTitle.Location = new Point(300, 20);
            lblTitle.Size = new Size(450, 45);
            this.Controls.Add(lblTitle);

            // Mã danh mục
            AddLabel("Mã danh mục:", 60, 100);

            txtId = new TextBox();
            txtId.Name = "txtId";
            txtId.Location = new Point(200, 100);
            txtId.Size = new Size(280, 30);
            txtId.ReadOnly = true;
            this.Controls.Add(txtId);

            // Tên danh mục
            AddLabel("Tên danh mục:", 60, 150);

            txtCategoryName = new TextBox();
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Location = new Point(200, 150);
            txtCategoryName.Size = new Size(280, 30);
            this.Controls.Add(txtCategoryName);

            // Mô tả
            AddLabel("Mô tả:", 60, 200);

            txtDescription = new TextBox();
            txtDescription.Name = "txtDescription";
            txtDescription.Location = new Point(200, 200);
            txtDescription.Size = new Size(600, 65);
            txtDescription.Multiline = true;
            this.Controls.Add(txtDescription);

            // Các nút chức năng
            btnLoad = CreateButton("Tải danh sách", "btnLoad", 60, 290);
            btnAdd = CreateButton("Thêm", "btnAdd", 220, 290);
            btnUpdate = CreateButton("Cập nhật", "btnUpdate", 380, 290);
            btnDelete = CreateButton("Xóa", "btnDelete", 540, 290);

            // Tìm kiếm
            AddLabel("Tìm kiếm:", 60, 360);

            txtKeyword = new TextBox();
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Location = new Point(200, 360);
            txtKeyword.Size = new Size(400, 30);
            this.Controls.Add(txtKeyword);

            btnSearch = CreateButton("Tìm kiếm", "btnSearch", 630, 355);

            // Tiêu đề bảng
            Label lblList = new Label();
            lblList.Text = "DANH SÁCH DANH MỤC";
            lblList.Location = new Point(60, 420);
            lblList.Size = new Size(350, 30);
            this.Controls.Add(lblList);

            // Bảng dữ liệu
            dgvCategories = new DataGridView();
            dgvCategories.Name = "dgvCategories";
            dgvCategories.Location = new Point(60, 460);
            dgvCategories.Size = new Size(850, 170);

            dgvCategories.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvCategories.ReadOnly = true;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCategories.RowHeadersVisible = false;
            dgvCategories.MultiSelect = false;

            this.Controls.Add(dgvCategories);

            // Gắn sự kiện cho các nút
            btnLoad.Click += btnLoad_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;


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

            this.Controls.Add(btnBack);
            // Sự kiện chọn dòng
            dgvCategories.CellClick += dgvCategories_CellClick;
        }

        // Hàm tạo Label
        private void AddLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(130, 30);
            this.Controls.Add(lbl);
        }

        // Hàm tạo Button
        private Button CreateButton(
            string text, string name, int x, int y)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Name = name;
            btn.Location = new Point(x, y);
            btn.Size = new Size(135, 40);

            this.Controls.Add(btn);

            return btn;
        }

        // Kiểm tra lỗi phản hồi từ API
        private async Task CheckResponse(HttpResponseMessage response)
        {
            if (response.StatusCode ==
                System.Net.HttpStatusCode.Unauthorized)
            {
                SessionManager.Logout();

                throw new Exception(
                    "Bạn chưa đăng nhập hoặc phiên đăng nhập đã hết hạn!"
                );
            }

            if (response.StatusCode ==
                System.Net.HttpStatusCode.Forbidden)
            {
                throw new Exception(
                    "Bạn không có quyền thực hiện chức năng này!"
                );
            }

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    "API trả về lỗi: " + error
                );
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

                HttpClient client = GetAuthenticatedClient();

                HttpResponseMessage response =
                    await client.GetAsync("categories");

                await CheckResponse(response);

                List<Category> categories =
                    await response.Content.ReadFromJsonAsync<List<Category>>();

                dgvCategories.DataSource = null;
                dgvCategories.DataSource = categories;

                MessageBox.Show(
                    "Tải danh sách danh mục thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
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

                HttpResponseMessage response =
                    await client.PostAsJsonAsync(
                        "categories",
                        newCategory
                    );

                await CheckResponse(response);

                MessageBox.Show("Thêm danh mục thành công!");

                ClearInputs();
                await LoadCategoriesWithoutMessage();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Thêm danh mục thất bại: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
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

                HttpResponseMessage response =
                    await client.PutAsJsonAsync(
                        "categories/" + id,
                        updateCategory
                    );

                await CheckResponse(response);

                MessageBox.Show("Cập nhật danh mục thành công!");

                ClearInputs();
                await LoadCategoriesWithoutMessage();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Cập nhật thất bại: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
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

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                HttpClient client = GetAuthenticatedClient();

                HttpResponseMessage response =
                    await client.DeleteAsync("categories/" + id);

                await CheckResponse(response);

                MessageBox.Show("Xóa danh mục thành công!");

                ClearInputs();
                await LoadCategoriesWithoutMessage();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Xóa thất bại: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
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

                string keyword = Uri.EscapeDataString(
                    txtKeyword.Text.Trim()
                );

                HttpResponseMessage response =
                    await client.GetAsync(
                        "categories/search?keyword=" + keyword
                    );

                await CheckResponse(response);

                List<Category> result =
                    await response.Content.ReadFromJsonAsync<List<Category>>();

                dgvCategories.DataSource = null;
                dgvCategories.DataSource = result;

                MessageBox.Show(
                    "Tìm kiếm hoàn tất! Tìm thấy " +
                    (result == null ? 0 : result.Count) +
                    " danh mục."
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tìm kiếm thất bại: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Tải lại bảng không hiện thông báo
        private async Task LoadCategoriesWithoutMessage()
        {
            HttpClient client = GetAuthenticatedClient();

            HttpResponseMessage response =
                await client.GetAsync("categories");

            await CheckResponse(response);

            List<Category> categories =
                await response.Content.ReadFromJsonAsync<List<Category>>();

            dgvCategories.DataSource = null;
            dgvCategories.DataSource = categories;
        }

        // Xóa thông tin trên các ô nhập
        private void ClearInputs()
        {
            txtId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
            dgvCategories.ClearSelection();
        }

        // Chọn dòng trong bảng
        private void dgvCategories_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];

                txtId.Text =
                    row.Cells["CategoryId"].Value == null
                    ? ""
                    : row.Cells["CategoryId"].Value.ToString();

                txtCategoryName.Text =
                    row.Cells["CategoryName"].Value == null
                    ? ""
                    : row.Cells["CategoryName"].Value.ToString();

                txtDescription.Text =
                    row.Cells["Description"].Value == null
                    ? ""
                    : row.Cells["Description"].Value.ToString();
            }
        }
    }

    // Model nhận dữ liệu danh mục từ API
    public class Category
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }

        public string Description { get; set; }
    }
}
