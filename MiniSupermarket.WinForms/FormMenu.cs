
using System;
using System.Drawing;
using System.Windows.Forms;


namespace MiniSupermarket.WinForms
{
    public partial class FormMenu : Form
    {
        private Button btnLogin;
        private Button btnCustomer;
        private Button btnCategory;
        private Button btnLogout;
        private Label lblStatus;

        public FormMenu()
        {
            InitializeMenu();
            UpdateMenu();
        }

        private void InitializeMenu()
        {
            this.Text = "QUẢN LÝ SIÊU THỊ MINI";
            this.Size = new Size(500, 430);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblStatus = new Label
            {
                Text = "Trạng thái: Chưa đăng nhập",
                Width = 400,
                Height = 30,
                Left = 50,
                Top = 20,
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnLogin = new Button
            {
                Text = "Đăng nhập hệ thống",
                Width = 220,
                Height = 50,
                Left = 130,
                Top = 65
            };

            btnCustomer = new Button
            {
                Text = "Quản lý khách hàng",
                Width = 220,
                Height = 50,
                Left = 130,
                Top = 130
            };

            btnCategory = new Button
            {
                Text = "Quản lý danh mục",
                Width = 220,
                Height = 50,
                Left = 130,
                Top = 195
            };

            btnLogout = new Button
            {
                Text = "Đăng xuất",
                Width = 220,
                Height = 50,
                Left = 130,
                Top = 260
            };

            btnLogin.Click += BtnLogin_Click;
            btnCustomer.Click += BtnCustomer_Click;
            btnCategory.Click += BtnCategory_Click;
            btnLogout.Click += BtnLogout_Click;

            Controls.Add(lblStatus);
            Controls.Add(btnLogin);
            Controls.Add(btnCustomer);
            Controls.Add(btnCategory);
            Controls.Add(btnLogout);
        }

        // Cập nhật trạng thái đăng nhập
        private void UpdateMenu()
        {
            bool isLoggedIn = SessionManager.IsLoggedIn;

            btnLogin.Enabled = !isLoggedIn;
            btnCustomer.Enabled = isLoggedIn;
            btnCategory.Enabled = isLoggedIn;
            btnLogout.Enabled = isLoggedIn;

            if (isLoggedIn)
            {
                lblStatus.Text =
                    "Đã đăng nhập - Quyền: "
                    + SessionManager.CurrentRole;
            }
            else
            {
                lblStatus.Text = "Trạng thái: Chưa đăng nhập";
            }
        }

        // ĐĂNG NHẬP
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            FormLogin loginForm = new FormLogin();

            loginForm.ShowDialog(this);

            loginForm.Dispose();

            // Chỉ cập nhật menu, không tự mở chức năng nào
            UpdateMenu();
        }

        // QUẢN LÝ KHÁCH HÀNG
        private void BtnCustomer_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsLoggedIn)
            {
                MessageBox.Show("Vui lòng đăng nhập trước!");
                return;
            }

            this.Hide();

            FormCustomerManagement customerForm =
                new FormCustomerManagement();

            customerForm.ShowDialog();

            customerForm.Dispose();

            this.Show();
            this.Activate();

            UpdateMenu();
        }

        // QUẢN LÝ DANH MỤC
        private void BtnCategory_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsLoggedIn)
            {
                MessageBox.Show("Vui lòng đăng nhập trước!");
                return;
            }

            this.Hide();

            FormCategoryManagement categoryForm =
                new FormCategoryManagement();

            categoryForm.ShowDialog();

            categoryForm.Dispose();

            this.Show();
            this.Activate();

            UpdateMenu();
        }

        // ĐĂNG XUẤT
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                SessionManager.Logout();

                UpdateMenu();

                MessageBox.Show("Đăng xuất thành công!");
            }
        }

        // ĐÓNG CHƯƠNG TRÌNH
        private void FormMenu_FormClosing(
            object sender, FormClosingEventArgs e)
        {
            SessionManager.Logout();
        }
    }
}
