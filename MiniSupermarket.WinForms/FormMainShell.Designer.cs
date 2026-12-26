namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.FlowLayoutPanel panelMenu;
        private System.Windows.Forms.Button btnPOS;
        private System.Windows.Forms.Button btnOrders;
        private System.Windows.Forms.Button btnCategory;
        private System.Windows.Forms.Button btnProduct;
        private System.Windows.Forms.Button btnCustomer;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnUserManage;
        private System.Windows.Forms.Panel panelUserFooter;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelTopHeader;
        private System.Windows.Forms.TableLayoutPanel headerLayout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Panel panelHeaderLine;
        private System.Windows.Forms.Panel panelMainContent;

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
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPOS = new System.Windows.Forms.Button();
            this.btnOrders = new System.Windows.Forms.Button();
            this.btnCategory = new System.Windows.Forms.Button();
            this.btnProduct = new System.Windows.Forms.Button();
            this.btnCustomer = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnUserManage = new System.Windows.Forms.Button();
            this.panelUserFooter = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.panelTopHeader = new System.Windows.Forms.Panel();
            this.headerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.panelHeaderLine = new System.Windows.Forms.Panel();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelMainContent = new System.Windows.Forms.Panel();

            this.panelSidebar.SuspendLayout();
            this.panelMenu.SuspendLayout();
            this.panelUserFooter.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.panelTopHeader.SuspendLayout();
            this.headerLayout.SuspendLayout();
            this.SuspendLayout();

            // panelSidebar
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.panelSidebar.Controls.Add(this.panelMenu);
            this.panelSidebar.Controls.Add(this.panelUserFooter);
            this.panelSidebar.Controls.Add(this.panelLogo);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(230, 720);
            this.panelSidebar.TabIndex = 0;

            // panelLogo
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(18, 23, 38);
            this.panelLogo.Controls.Add(this.lblLogo);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(230, 64);

            // lblLogo
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Text = "🛒 MiniMart POS";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLogo.UseMnemonic = false;

            // panelMenu
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.panelMenu.Controls.Add(this.btnPOS);
            this.panelMenu.Controls.Add(this.btnOrders);
            this.panelMenu.Controls.Add(this.btnCategory);
            this.panelMenu.Controls.Add(this.btnProduct);
            this.panelMenu.Controls.Add(this.btnCustomer);
            this.panelMenu.Controls.Add(this.btnReports);
            this.panelMenu.Controls.Add(this.btnUserManage);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.panelMenu.Size = new System.Drawing.Size(230, 596);
            this.panelMenu.WrapContents = false;

            this.ConfigureNavButton(this.btnPOS, "btnPOS", "🛒  Bán hàng (POS)", 0);
            this.btnPOS.Click += new System.EventHandler(this.btnPOS_Click);

            this.ConfigureNavButton(this.btnOrders, "btnOrders", "🧾  Hóa đơn & Chi tiết", 1);
            this.btnOrders.Click += new System.EventHandler(this.btnOrders_Click);

            this.ConfigureNavButton(this.btnCategory, "btnCategory", "📁  Quản lý Danh mục", 2);
            this.btnCategory.Click += new System.EventHandler(this.btnCategory_Click);

            this.ConfigureNavButton(this.btnProduct, "btnProduct", "📦  Quản lý Sản phẩm", 3);
            this.btnProduct.Click += new System.EventHandler(this.btnProduct_Click);

            this.ConfigureNavButton(this.btnCustomer, "btnCustomer", "👥  Quản lý Khách hàng", 4);
            this.btnCustomer.Click += new System.EventHandler(this.btnCustomer_Click);

            this.ConfigureNavButton(this.btnReports, "btnReports", "📊  Báo cáo Doanh thu", 5);
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);

            this.ConfigureNavButton(this.btnUserManage, "btnUserManage", "🛡  Quản trị Tài khoản", 6);
            this.btnUserManage.Click += new System.EventHandler(this.btnUserManage_Click);

            // panelUserFooter
            this.panelUserFooter.BackColor = System.Drawing.Color.FromArgb(18, 23, 38);
            this.panelUserFooter.Controls.Add(this.btnLogout);
            this.panelUserFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelUserFooter.Name = "panelUserFooter";
            this.panelUserFooter.Padding = new System.Windows.Forms.Padding(12, 9, 12, 9);
            this.panelUserFooter.Size = new System.Drawing.Size(230, 60);

            // btnLogout
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Text = "🚪  Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // panelTopHeader
            this.panelTopHeader.BackColor = System.Drawing.Color.White;
            this.panelTopHeader.Controls.Add(this.headerLayout);
            this.panelTopHeader.Controls.Add(this.panelHeaderLine);
            this.panelTopHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopHeader.Name = "panelTopHeader";
            this.panelTopHeader.Size = new System.Drawing.Size(1050, 60);

            // headerLayout
            this.headerLayout.ColumnCount = 2;
            this.headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.headerLayout.Controls.Add(this.lblTitle, 0, 0);
            this.headerLayout.Controls.Add(this.lblUserInfo, 1, 0);
            this.headerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerLayout.Name = "headerLayout";
            this.headerLayout.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.headerLayout.RowCount = 1;
            this.headerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // lblTitle
            this.lblTitle.AutoEllipsis = true;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.UseMnemonic = false;

            // lblUserInfo
            this.lblUserInfo.AutoEllipsis = true;
            this.lblUserInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Text = "Xin chào: ...";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblUserInfo.UseMnemonic = false;

            // panelHeaderLine
            this.panelHeaderLine.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.panelHeaderLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelHeaderLine.Name = "panelHeaderLine";
            this.panelHeaderLine.Size = new System.Drawing.Size(1050, 1);

            // panelMainContent
            this.panelMainContent.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.panelMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMainContent.Name = "panelMainContent";
            this.panelMainContent.Padding = new System.Windows.Forms.Padding(12);
            this.panelMainContent.Size = new System.Drawing.Size(1050, 660);

            // FormMainShell
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.panelMainContent);
            this.Controls.Add(this.panelTopHeader);
            this.Controls.Add(this.panelSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.MinimumSize = new System.Drawing.Size(1100, 650);
            this.Name = "FormMainShell";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";
            this.Load += new System.EventHandler(this.FormMainShell_Load);

            this.panelSidebar.ResumeLayout(false);
            this.panelMenu.ResumeLayout(false);
            this.panelUserFooter.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.panelTopHeader.ResumeLayout(false);
            this.headerLayout.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void ConfigureNavButton(System.Windows.Forms.Button btn, string name, string text, int tabIndex)
        {
            btn.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(35, 52, 84);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            btn.ForeColor = System.Drawing.Color.White;
            btn.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            btn.Name = name;
            btn.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btn.Size = new System.Drawing.Size(230, 45);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = false;
        }

        #endregion
    }
}
