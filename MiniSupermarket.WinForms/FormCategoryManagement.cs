
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        // Khai báo các điều khiển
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

        public FormCategoryManagement()
        {
            // Không gọi InitializeComponent vì giao diện
            // được tạo trực tiếp bằng code.
            CreateInterface();
        }

        // Hàm tạo giao diện
        private void CreateInterface()
        {
            this.Text = "Quản lý danh mục - MiniSupermarket";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 248, 243);
            this.Font = new Font("Segoe UI", 10);

            // Tiêu đề
            Label lblTitle = new Label();
            lblTitle.Text = "QUẢN LÝ DANH MỤC";
            lblTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(22, 101, 52);
            lblTitle.Location = new Point(300, 20);
            lblTitle.Size = new Size(450, 45);
            this.Controls.Add(lblTitle);

            // Label mã danh mục
            AddLabel("Mã danh mục:", 60, 100);

            txtId = new TextBox();
            txtId.Name = "txtId";
            txtId.Location = new Point(200, 100);
            txtId.Size = new Size(280, 30);
            txtId.ReadOnly = true;
            this.Controls.Add(txtId);

            // Label tên danh mục
            AddLabel("Tên danh mục:", 60, 150);

            txtCategoryName = new TextBox();
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Location = new Point(200, 150);
            txtCategoryName.Size = new Size(280, 30);
            this.Controls.Add(txtCategoryName);

            // Label mô tả
            AddLabel("Mô tả:", 60, 200);

            txtDescription = new TextBox();
            txtDescription.Name = "txtDescription";
            txtDescription.Location = new Point(200, 200);
            txtDescription.Size = new Size(600, 65);
            txtDescription.Multiline = true;
            this.Controls.Add(txtDescription);

            // Các nút chức năng
            btnLoad = CreateButton("Tải danh sách", "btnLoad",
                60, 290, Color.ForestGreen);

            btnAdd = CreateButton("Thêm", "btnAdd",
                220, 290, Color.SeaGreen);

            btnUpdate = CreateButton("Cập nhật", "btnUpdate",
                380, 290, Color.RoyalBlue);

            btnDelete = CreateButton("Xóa", "btnDelete",
                540, 290, Color.IndianRed);

            // Tìm kiếm
            AddLabel("Tìm kiếm:", 60, 360);

            txtKeyword = new TextBox();
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Location = new Point(200, 360);
            txtKeyword.Size = new Size(400, 30);
            this.Controls.Add(txtKeyword);

            btnSearch = CreateButton("Tìm kiếm", "btnSearch",
                630, 355, Color.ForestGreen);

            // Tiêu đề bảng
            Label lblList = new Label();
            lblList.Text = "DANH SÁCH DANH MỤC";
            lblList.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblList.ForeColor = Color.FromArgb(22, 101, 52);
            lblList.Location = new Point(60, 420);
            lblList.Size = new Size(350, 30);
            this.Controls.Add(lblList);

            // DataGridView
            dgvCategories = new DataGridView();
            dgvCategories.Name = "dgvCategories";
            dgvCategories.Location = new Point(60, 460);
            dgvCategories.Size = new Size(850, 170);

            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.BorderStyle = BorderStyle.None;
            dgvCategories.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvCategories.ReadOnly = true;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCategories.RowHeadersVisible = false;
            dgvCategories.MultiSelect = false;

            this.Controls.Add(dgvCategories);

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
            lbl.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lbl);
        }

        // Hàm tạo Button
        private Button CreateButton(
            string text, string name,
            int x, int y, Color color)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Name = name;
            btn.Location = new Point(x, y);
            btn.Size = new Size(135, 40);

            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            this.Controls.Add(btn);

            return btn;
        }

        // Sự kiện chọn dòng trong bảng
        private void dgvCategories_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];

                txtId.Text =
                    row.Cells["CategoryId"].Value?.ToString() ?? "";

                txtCategoryName.Text =
                    row.Cells["CategoryName"].Value?.ToString() ?? "";

                txtDescription.Text =
                    row.Cells["Description"].Value?.ToString() ?? "";
            }
        }
    }
}
