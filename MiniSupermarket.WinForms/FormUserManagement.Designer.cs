namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label lblListTitle;
        private System.Windows.Forms.DataGridView dgvUsers;

        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelRightBody;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblSelectedId;
        private System.Windows.Forms.TextBox txtSelectedId;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.Button btnToggleLock;
        private System.Windows.Forms.Button btnRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.lblListTitle = new System.Windows.Forms.Label();
            this.dgvUsers = new System.Windows.Forms.DataGridView();

            this.panelRight = new System.Windows.Forms.Panel();
            this.panelRightBody = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblSelectedId = new System.Windows.Forms.Label();
            this.txtSelectedId = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cboRole = new System.Windows.Forms.ComboBox();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.btnToggleLock = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();

            this.mainLayout.SuspendLayout();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.panelRight.SuspendLayout();
            this.panelRightBody.SuspendLayout();
            this.SuspendLayout();

            // mainLayout
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.mainLayout.Controls.Add(this.panelLeft, 0, 0);
            this.mainLayout.Controls.Add(this.panelRight, 1, 0);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.RowCount = 1;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // panelLeft
            this.panelLeft.BackColor = System.Drawing.Color.White;
            this.panelLeft.Controls.Add(this.dgvUsers);
            this.panelLeft.Controls.Add(this.lblListTitle);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeft.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.panelLeft.Padding = new System.Windows.Forms.Padding(12);

            this.lblListTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblListTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblListTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.lblListTitle.Height = 32;
            this.lblListTitle.Text = "DANH SÁCH TÀI KHOẢN NHÂN VIÊN";
            this.lblListTitle.UseMnemonic = false;

            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvUsers.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvUsers.ColumnHeadersHeight = 34;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsers.EnableHeadersVisualStyles = false;
            this.dgvUsers.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.RowTemplate.Height = 30;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellClick);

            // panelRight
            this.panelRight.BackColor = System.Drawing.Color.White;
            this.panelRight.Controls.Add(this.panelRightBody);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.panelRight.Padding = new System.Windows.Forms.Padding(16);

            // panelRightBody (Dock=Top stacked bottom-to-top)
            this.panelRightBody.AutoScroll = true;
            this.panelRightBody.Controls.Add(this.btnRefresh);
            this.panelRightBody.Controls.Add(Spacer(8));
            this.panelRightBody.Controls.Add(this.btnToggleLock);
            this.panelRightBody.Controls.Add(Spacer(8));
            this.panelRightBody.Controls.Add(this.btnResetPassword);
            this.panelRightBody.Controls.Add(Spacer(8));
            this.panelRightBody.Controls.Add(this.btnAddUser);
            this.panelRightBody.Controls.Add(Spacer(16));
            this.panelRightBody.Controls.Add(this.cboRole);
            this.panelRightBody.Controls.Add(this.lblRole);
            this.panelRightBody.Controls.Add(Spacer(8));
            this.panelRightBody.Controls.Add(this.txtPassword);
            this.panelRightBody.Controls.Add(this.lblPassword);
            this.panelRightBody.Controls.Add(Spacer(8));
            this.panelRightBody.Controls.Add(this.txtFullName);
            this.panelRightBody.Controls.Add(this.lblFullName);
            this.panelRightBody.Controls.Add(Spacer(8));
            this.panelRightBody.Controls.Add(this.txtUsername);
            this.panelRightBody.Controls.Add(this.lblUsername);
            this.panelRightBody.Controls.Add(Spacer(8));
            this.panelRightBody.Controls.Add(this.txtSelectedId);
            this.panelRightBody.Controls.Add(this.lblSelectedId);
            this.panelRightBody.Controls.Add(Spacer(6));
            this.panelRightBody.Controls.Add(this.lblFormTitle);
            this.panelRightBody.Dock = System.Windows.Forms.DockStyle.Fill;

            this.lblFormTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.lblFormTitle.Height = 28;
            this.lblFormTitle.Text = "THÔNG TIN & PHÂN QUYỀN TÀI KHOẢN";
            this.lblFormTitle.UseMnemonic = false;

            this.ConfigureFieldLabel(this.lblSelectedId, "ID tài khoản đang chọn:");
            this.txtSelectedId.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtSelectedId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSelectedId.ReadOnly = true;

            this.ConfigureFieldLabel(this.lblUsername, "Tên đăng nhập (Username):");
            this.txtUsername.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.ConfigureFieldLabel(this.lblFullName, "Họ và tên nhân viên:");
            this.txtFullName.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.ConfigureFieldLabel(this.lblPassword, "Mật khẩu (tạo mới / đặt lại):");
            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.UseSystemPasswordChar = true;

            this.ConfigureFieldLabel(this.lblRole, "Vai trò (Role):");
            this.cboRole.Dock = System.Windows.Forms.DockStyle.Top;
            this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRole.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.ConfigureActionButton(this.btnAddUser, "Thêm tài khoản mới", System.Drawing.Color.FromArgb(22, 163, 74));
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);

            this.ConfigureActionButton(this.btnResetPassword, "Đặt lại mật khẩu (123456)", System.Drawing.Color.FromArgb(41, 100, 180));
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);

            this.ConfigureActionButton(this.btnToggleLock, "Khóa / Mở khóa tài khoản", System.Drawing.Color.FromArgb(217, 119, 6));
            this.btnToggleLock.Click += new System.EventHandler(this.btnToggleLock_Click);

            this.ConfigureActionButton(this.btnRefresh, "Tải lại danh sách", System.Drawing.Color.FromArgb(100, 116, 139));
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // FormUserManagement
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1026, 636);
            this.Controls.Add(this.mainLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FormUserManagement";
            this.Text = "Quản trị Tài khoản & Phân quyền";
            this.Load += new System.EventHandler(this.FormUserManagement_Load);

            this.mainLayout.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.panelRightBody.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void ConfigureFieldLabel(System.Windows.Forms.Label lbl, string text)
        {
            lbl.Dock = System.Windows.Forms.DockStyle.Top;
            lbl.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lbl.Height = 22;
            lbl.Text = text;
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lbl.UseMnemonic = false;
        }

        private void ConfigureActionButton(System.Windows.Forms.Button btn, string text, System.Drawing.Color color)
        {
            btn.BackColor = color;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.Dock = System.Windows.Forms.DockStyle.Top;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btn.ForeColor = System.Drawing.Color.White;
            btn.Height = 38;
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;
        }

        private static System.Windows.Forms.Panel Spacer(int height)
        {
            return new System.Windows.Forms.Panel
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = height
            };
        }

        #endregion
    }
}
