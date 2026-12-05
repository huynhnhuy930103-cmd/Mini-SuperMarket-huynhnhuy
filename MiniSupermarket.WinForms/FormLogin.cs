
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        private Label lblTitle;
        private Label lblUser;
        private Label lblPass;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;

        public FormLogin()
        {
            InitializeComponent();
            CreateLoginUI();
        }

        // Tạo giao diện đăng nhập
        private void CreateLoginUI()
        {
            this.Text = "Đăng nhập hệ thống";
            this.Size = new Size(450, 380);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            lblTitle = new Label();
            lblTitle.Text = "MINI SUPERMARKET";
            lblTitle.Font = new Font("Arial", 18, FontStyle.Bold);
            lblTitle.AutoSize = false;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(50, 35);
            lblTitle.Size = new Size(330, 40);

            lblUser = new Label();
            lblUser.Text = "Tên đăng nhập:";
            lblUser.Location = new Point(50, 110);
            lblUser.Size = new Size(130, 25);

            txtUser = new TextBox();
            txtUser.Location = new Point(180, 108);
            txtUser.Size = new Size(200, 25);

            lblPass = new Label();
            lblPass.Text = "Mật khẩu:";
            lblPass.Location = new Point(50, 165);
            lblPass.Size = new Size(130, 25);

            txtPass = new TextBox();
            txtPass.Location = new Point(180, 163);
            txtPass.Size = new Size(200, 25);
            txtPass.UseSystemPasswordChar = true;

            btnLogin = new Button();
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.Location = new Point(110, 230);
            btnLogin.Size = new Size(220, 40);
            btnLogin.Click += btnLogin_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(btnLogin);

            this.AcceptButton = btnLogin;
        }

        // Xử lý đăng nhập
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text;

            if (string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password))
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
                btnLogin.Text = "Đang đăng nhập...";

                bool success = await ApiClientService.LoginAsync(
                    username,
                    password
                );

                if (success)
                {
                    MessageBox.Show(
                        "Đăng nhập thành công với quyền: " +
                        SessionManager.CurrentRole,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Sai tài khoản hoặc mật khẩu!",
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
                btnLogin.Text = "Đăng nhập hệ thống";
            }
        }
    }
}
