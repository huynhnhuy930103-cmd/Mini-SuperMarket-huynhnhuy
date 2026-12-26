using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormMainShell : Form
    {
        // Biến lưu trữ Form con đang được kích hoạt hiển thị
        private Form _activeForm = null;

        // Cờ báo hiệu người dùng bấm Đăng xuất để Program.cs mở lại FormLogin
        public bool IsLogoutRequested { get; private set; }

        public FormMainShell()
        {
            InitializeComponent();
        }

        private void FormMainShell_Load(object sender, EventArgs e)
        {
            if (!SessionManager.IsLoggedIn || string.IsNullOrWhiteSpace(SessionManager.CurrentRole))
            {
                MessageBox.Show(
                    "Vui lòng đăng nhập để sử dụng hệ thống!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                IsLogoutRequested = true;
                this.Close();
                return;
            }

            // 1. Hiển thị thông tin phiên người dùng đăng nhập
            lblUserInfo.Text = string.Format(
                "Nhân viên: {0} | Vai trò: [{1}]",
                SessionManager.CurrentUsername,
                SessionManager.CurrentRole
            );

            // 2. Kích hoạt phân quyền giao diện theo vai trò (Role-Based Access Control)
            ApplyRolePermissions(SessionManager.CurrentRole);

            // 3. Mở màn hình mặc định tương ứng với vai trò
            OpenDefaultScreenByRole(SessionManager.CurrentRole);
        }

        /// <summary>
        /// Hàm nhúng động một Form con vào vùng panelMainContent
        /// </summary>
        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            // Đóng và giải phóng form con cũ để tránh rò rỉ bộ nhớ
            if (_activeForm != null)
            {
                _activeForm.Close();
                _activeForm.Dispose();
                _activeForm = null;
            }

            HighlightActiveButton(senderButton);
            _activeForm = childForm;

            childForm.TopLevel = false;                         // Bỏ thuộc tính cửa sổ độc lập cấp cao nhất
            childForm.FormBorderStyle = FormBorderStyle.None;   // Bỏ viền và thanh tiêu đề Windows
            childForm.Dock = DockStyle.Fill;                    // Tràn toàn bộ vùng panelMainContent

            panelMainContent.Controls.Clear();                  // Dọn dẹp màn hình cũ
            panelMainContent.Controls.Add(childForm);           // Thêm form mới vào vùng chứa
            panelMainContent.Tag = childForm;

            lblTitle.Text = screenTitle;                        // Đồng bộ tên màn hình trên Header
            childForm.BringToFront();
            childForm.Show();
        }

        /// <summary>
        /// Làm nổi bật nút menu bên Sidebar đang được chọn
        /// </summary>
        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Control ctrl in panelMenu.Controls)
            {
                Button btn = ctrl as Button;
                if (btn != null && btn != btnLogout)
                {
                    btn.BackColor = Color.FromArgb(24, 30, 48); // Màu gốc
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
                }
            }

            if (activeButton != null)
            {
                activeButton.BackColor = Color.FromArgb(41, 100, 180); // Màu xanh active
                activeButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
        }

        /// <summary>
        /// Phân định quyền truy cập hiển thị trên Sidebar theo vai trò người dùng
        /// </summary>
        private void ApplyRolePermissions(string role)
        {
            switch (role.ToUpperInvariant())
            {
                case "ADMIN":
                    // Quản trị viên: Có toàn quyền sử dụng tất cả các nút
                    btnPOS.Visible = true;
                    btnOrders.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    break;

                case "CASHIER":
                    // Thu ngân: Truy cập Bán hàng (POS), Hóa đơn & Chi tiết, Sản phẩm và Khách hàng
                    btnPOS.Visible = true;
                    btnOrders.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnCategory.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    break;

                case "WAREHOUSE":
                    // Thủ kho: Chỉ quản lý Danh mục nhóm hàng và Sản phẩm tồn kho
                    btnPOS.Visible = false;
                    btnOrders.Visible = false;
                    btnCustomer.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    break;

                default:
                    // Vai trò không xác định: Khóa toàn bộ
                    MessageBox.Show(
                        "Tài khoản chưa được cấp quyền hạn hợp lệ!",
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    SessionManager.Logout();
                    IsLogoutRequested = true;
                    this.Close();
                    break;
            }
        }

        /// <summary>
        /// Điều hướng ngay vào màn hình đúng chuyên môn của từng vai trò
        /// </summary>
        private void OpenDefaultScreenByRole(string role)
        {
            switch (role.ToUpperInvariant())
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
                    break;

                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
                    break;

                case "CASHIER":
                    OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                    break;
            }
        }

        // Helper kiểm tra vai trò (Phân quyền lớp 2 - cấp Action)
        private bool HasRole(params string[] allowedRoles)
        {
            string current = SessionManager.CurrentRole ?? string.Empty;
            foreach (string r in allowedRoles)
            {
                if (current.Equals(r, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        // 1. Quản lý Danh mục (Admin & Warehouse)
        private void btnCategory_Click(object sender, EventArgs e)
        {
            if (!HasRole("Admin", "Warehouse"))
            {
                MessageBox.Show("Bạn không có quyền truy cập quản lý danh mục!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
        }

        // 2. Bán hàng POS (Admin & Cashier)
        private void btnPOS_Click(object sender, EventArgs e)
        {
            if (!HasRole("Admin", "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền truy cập quầy bán hàng POS!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
        }

        // 2b. Xem Hóa đơn & Chi tiết hóa đơn (Admin & Cashier)
        private void btnOrders_Click(object sender, EventArgs e)
        {
            if (!HasRole("Admin", "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền xem hóa đơn bán hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormOrders(), "DANH SÁCH HÓA ĐƠN & CHI TIẾT (ORDER / ORDER DETAIL)", btnOrders);
        }

        // 3. Quản lý Sản phẩm (Admin, Warehouse & Cashier)
        private void btnProduct_Click(object sender, EventArgs e)
        {
            if (!HasRole("Admin", "Warehouse", "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền truy cập quản lý sản phẩm & kho hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
        }

        // 4. Quản lý Khách hàng (Admin & Cashier)
        private void btnCustomer_Click(object sender, EventArgs e)
        {
            if (!HasRole("Admin", "Cashier"))
            {
                MessageBox.Show("Bạn không có quyền truy cập quản lý khách hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
        }

        // 5. Báo cáo Doanh thu (Chỉ Admin - Phân quyền hai lớp Defense-in-Depth)
        private void btnReports_Click(object sender, EventArgs e)
        {
            if (!SessionManager.CurrentRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Bạn không có quyền xem dữ liệu tài chính của siêu thị!",
                    "Từ chối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop
                );
                return;
            }
            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT", btnReports);
        }

        // 6. Quản trị Tài khoản Người dùng (Chỉ Admin)
        private void btnUserManage_Click(object sender, EventArgs e)
        {
            if (!SessionManager.CurrentRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    "Chỉ Quản trị viên (Admin) mới được phép quản lý tài khoản!",
                    "Từ chối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop
                );
                return;
            }
            OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
        }

        // Sự kiện Đăng xuất phiên làm việc
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất phiên làm việc?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                if (_activeForm != null)
                {
                    _activeForm.Close();
                    _activeForm.Dispose();
                    _activeForm = null;
                }

                SessionManager.Logout();
                IsLogoutRequested = true;
                this.Close();
            }
        }
    }
}
