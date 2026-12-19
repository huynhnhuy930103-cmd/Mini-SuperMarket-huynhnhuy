using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormMenu : Form
    {
        // Giao diện chính
        private Panel panelSidebar;
        private Panel panelHeader;
        private Panel panelMain;

        private Label lblTitle;
        private Label lblUser;

        // Các nút chức năng
        private Button btnLogin;
        private Button btnPOS;
        private Button btnProduct;
        private Button btnUser;
        private Button btnCategory;
        private Button btnCustomer;
        private Button btnReport;
        private Button btnLogout;

        public FormMenu()
        {
            InitializeMenu();

            this.FormClosing += FormMenu_FormClosing;

            UpdateMenu();
        }

        // ==========================================
        // 1. KHỞI TẠO GIAO DIỆN SHELL
        // ==========================================
        private void InitializeMenu()
        {
            this.Text = "MINI SUPERMARKET - QUẢN LÝ SIÊU THỊ";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 650);
            this.BackColor = Color.White;

            // SIDEBAR
            panelSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = Color.FromArgb(35, 47, 62)
            };

            Label lblLogo = new Label
            {
                Text = "MINI SUPERMARKET",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 75,
                TextAlign = ContentAlignment.MiddleCenter
            };

            panelSidebar.Controls.Add(lblLogo);

            // HEADER
            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.White
            };

            lblTitle = new Label
            {
                Text = "HỆ THỐNG QUẢN LÝ SIÊU THỊ",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 47, 62),
                AutoSize = true,
                Location = new Point(25, 18)
            };

            lblUser = new Label
            {
                Text = "Chưa đăng nhập",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.DimGray,
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(850, 23)
            };

            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblUser);

            // VÙNG HIỂN THỊ FORM CON
            panelMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(10)
            };

            // TẠO NÚT SIDEBAR
            btnLogin = CreateMenuButton("Đăng nhập");
            btnPOS = CreateMenuButton("Bán hàng (POS)");
            btnProduct = CreateMenuButton("Quản lý sản phẩm");
            btnUser = CreateMenuButton("Quản lý người dùng");
            btnCategory = CreateMenuButton("Quản lý danh mục");
            btnCustomer = CreateMenuButton("Quản lý khách hàng");
            btnReport = CreateMenuButton("Báo cáo nhanh");
            btnLogout = CreateMenuButton("Đăng xuất");

            // GẮN SỰ KIỆN
            btnLogin.Click += BtnLogin_Click;
            btnPOS.Click += (s, e) => OpenChildForm(CreatePlaceholder("Bán hàng (POS)"));
            btnProduct.Click += (s, e) => OpenChildForm(CreatePlaceholder("Quản lý sản phẩm"));
            btnUser.Click += (s, e) => OpenChildForm(CreatePlaceholder("Quản lý người dùng"));
            btnCategory.Click += (s, e) => OpenChildForm(new FormCategoryManagement());
            btnCustomer.Click += (s, e) => OpenChildForm(new FormCustomerManagement());
            btnReport.Click += (s, e) => OpenChildForm(CreatePlaceholder("Báo cáo nhanh"));
            btnLogout.Click += BtnLogout_Click;

            // SẮP XẾP NÚT TRÊN SIDEBAR
            FlowLayoutPanel menuFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(10, 15, 10, 10),
                AutoScroll = true
            };

            menuFlow.Controls.Add(btnLogin);
            menuFlow.Controls.Add(btnPOS);
            menuFlow.Controls.Add(btnProduct);
            menuFlow.Controls.Add(btnUser);
            menuFlow.Controls.Add(btnCategory);
            menuFlow.Controls.Add(btnCustomer);
            menuFlow.Controls.Add(btnReport);
            menuFlow.Controls.Add(btnLogout);

            panelSidebar.Controls.Add(menuFlow);
            panelSidebar.Controls.Add(lblLogo);

            // THÊM VÀO FORM
            this.Controls.Add(panelMain);
            this.Controls.Add(panelHeader);
            this.Controls.Add(panelSidebar);
        }

        // ==========================================
        // 2. TẠO NÚT MENU
        // ==========================================
        private Button CreateMenuButton(string text)
        {
            return new Button
            {
                Text = text,
                Width = 195,
                Height = 45,
                Margin = new Padding(0, 5, 0, 5),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(48, 63, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Cursor = Cursors.Hand
            };
        }

        // ==========================================
        // 3. MỞ FORM CON TRONG MAIN PANEL
        // ==========================================
        private void OpenChildForm(Form childForm)
        {
            panelMain.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelMain.Controls.Add(childForm);
            childForm.Show();
        }

        // ==========================================
        // 4. FORM TẠM CHO CHỨC NĂNG CHƯA TẠO
        // ==========================================
        private Form CreatePlaceholder(string title)
        {
            Form form = new Form
            {
                BackColor = Color.White
            };

            Label label = new Label
            {
                Text = title + "\n\nChức năng đang được xây dựng.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 47, 62)
            };

            form.Controls.Add(label);

            return form;
        }

        // ==========================================
        // 5. CẬP NHẬT MENU THEO ROLE
        // ==========================================
        private void UpdateMenu()
        {
            bool isLoggedIn = SessionManager.IsLoggedIn;

            // Ẩn toàn bộ chức năng trước
            btnLogin.Visible = !isLoggedIn;
            btnPOS.Visible = false;
            btnProduct.Visible = false;
            btnUser.Visible = false;
            btnCategory.Visible = false;
            btnCustomer.Visible = false;
            btnReport.Visible = false;
            btnLogout.Visible = isLoggedIn;

            if (!isLoggedIn)
            {
                lblUser.Text = "Chưa đăng nhập";
                panelMain.Controls.Clear();

                Label welcome = new Label
                {
                    Text = "CHÀO MỪNG ĐẾN VỚI MINI SUPERMARKET\n\nVui lòng đăng nhập để sử dụng hệ thống.",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 18, FontStyle.Bold),
                    ForeColor = Color.FromArgb(35, 47, 62)
                };

                panelMain.Controls.Add(welcome);
                return;
            }

            string role = SessionManager.CurrentRole;

            lblUser.Text = "Quyền: " + role;

            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnPOS.Visible = true;
                btnProduct.Visible = true;
                btnUser.Visible = true;
                btnCategory.Visible = true;
                btnCustomer.Visible = true;
                btnReport.Visible = true;

                // Mặc định mở quản lý danh mục
                OpenChildForm(new FormCategoryManagement());
            }
            else if (role.Equals("Cashier", StringComparison.OrdinalIgnoreCase))
            {
                btnPOS.Visible = true;
                btnCustomer.Visible = true;

                // Mặc định mở POS
                OpenChildForm(CreatePlaceholder("Bán hàng (POS)"));
            }
            else
            {
                MessageBox.Show(
                    "Role tài khoản không được hỗ trợ: " + role,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // ==========================================
        // 6. ĐĂNG NHẬP
        // ==========================================
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            using (FormLogin loginForm = new FormLogin())
            {
                loginForm.ShowDialog(this);
            }

            if (SessionManager.IsLoggedIn)
            {
                UpdateMenu();
            }
        }

        // ==========================================
        // 7. ĐĂNG XUẤT
        // ==========================================
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                SessionManager.Logout();

                UpdateMenu();

                MessageBox.Show(
                    "Đăng xuất thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // ==========================================
        // 8. ĐÓNG CHƯƠNG TRÌNH
        // ==========================================
        private void FormMenu_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            SessionManager.Logout();
        }
    }
}