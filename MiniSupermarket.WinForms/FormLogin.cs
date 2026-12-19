using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUser;
        private Label lblPass;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
        private Label lblHint;

        public FormLogin()
        {
            InitializeComponent();
            CreateLoginUI();
        }

        // Tạo giao diện đăng nhập
        private void CreateLoginUI()
        {
            this.Text = "Đăng nhập hệ thống - MiniMart POS";
            this.Size = new Size(460, 410);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(244, 245, 247);

            panelHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 95,
                BackColor = Color.FromArgb(24, 30, 48)
            };

            lblTitle = new Label
            {
                Text = "MINIMART POS",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 18),
                Size = new Size(405, 36)
            };

            lblSubtitle = new Label
            {
                Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(200, 210, 230),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 56),
                Size = new Size(405, 24),
                UseMnemonic = false
            };

            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblSubtitle);

            lblUser = new Label
            {
                Text = "Tên đăng nhập:",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Location = new Point(55, 132),
                Size = new Size(130, 25)
            };

            txtUser = new TextBox
            {
                Font = new Font("Segoe UI", 10.5f),
                Location = new Point(185, 128),
                Size = new Size(210, 28)
            };

            lblPass = new Label
            {
                Text = "Mật khẩu:",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Location = new Point(55, 184),
                Size = new Size(130, 25)
            };

            txtPass = new TextBox
            {
                Font = new Font("Segoe UI", 10.5f),
                Location = new Point(185, 180),
                Size = new Size(210, 28),
                UseSystemPasswordChar = true
            };

            btnLogin = new Button
            {
                Text = "ĐĂNG NHẬP HỆ THỐNG",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(41, 100, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(55, 242),
                Size = new Size(340, 44),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += btnLogin_Click;

            lblHint = new Label
            {
                Text = "Tài khoản mẫu (MK: 123456): admin01 | cashier01 | ware01",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = Color.DimGray,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 308),
                Size = new Size(410, 24)
            };

            this.Controls.Add(panelHeader);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(btnLogin);
            this.Controls.Add(lblHint);

            this.AcceptButton = btnLogin;
        }

        // Xử lý đăng nhập
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ tài khoản và mật khẩu!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                btnLogin.Enabled = false;
                btnLogin.Text = "ĐANG ĐĂNG NHẬP...";

                bool success = await ApiClientService.LoginAsync(username, password);

                if (success)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    string errorMsg = string.IsNullOrEmpty(ApiClientService.LastErrorMessage)
                        ? "Sai tài khoản hoặc mật khẩu!"
                        : ApiClientService.LastErrorMessage;

                    MessageBox.Show(
                        errorMsg,
                        "Đăng nhập thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối đến Server: " + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "ĐĂNG NHẬP HỆ THỐNG";
            }
        }
    }
}
