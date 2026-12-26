namespace MiniSupermarket.WinForms
{
    partial class FormOrders
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTopFilter;
        private System.Windows.Forms.FlowLayoutPanel filterFlow;
        private System.Windows.Forms.Label lblKeyword;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.CheckBox chkFilterDate;
        private System.Windows.Forms.DateTimePicker dtpOrderDate;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblOrderCount;

        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.Panel panelOrders;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.DataGridView dgvOrders;

        private System.Windows.Forms.Panel panelOrderDetails;
        private System.Windows.Forms.Panel panelDetailHeader;
        private System.Windows.Forms.Label lblOrderDetailTitle;
        private System.Windows.Forms.Label lblSelectedOrderInfo;
        private System.Windows.Forms.DataGridView dgvOrderDetails;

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
            this.panelTopFilter = new System.Windows.Forms.Panel();
            this.filterFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblKeyword = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.chkFilterDate = new System.Windows.Forms.CheckBox();
            this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblOrderCount = new System.Windows.Forms.Label();

            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.panelOrders = new System.Windows.Forms.Panel();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.dgvOrders = new System.Windows.Forms.DataGridView();

            this.panelOrderDetails = new System.Windows.Forms.Panel();
            this.panelDetailHeader = new System.Windows.Forms.Panel();
            this.lblOrderDetailTitle = new System.Windows.Forms.Label();
            this.lblSelectedOrderInfo = new System.Windows.Forms.Label();
            this.dgvOrderDetails = new System.Windows.Forms.DataGridView();

            this.panelTopFilter.SuspendLayout();
            this.filterFlow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.panelOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.panelOrderDetails.SuspendLayout();
            this.panelDetailHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).BeginInit();
            this.SuspendLayout();

            // panelTopFilter
            this.panelTopFilter.BackColor = System.Drawing.Color.White;
            this.panelTopFilter.Controls.Add(this.filterFlow);
            this.panelTopFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopFilter.Height = 62;
            this.panelTopFilter.Padding = new System.Windows.Forms.Padding(14, 12, 14, 10);

            this.filterFlow.Controls.Add(this.lblKeyword);
            this.filterFlow.Controls.Add(this.txtKeyword);
            this.filterFlow.Controls.Add(this.chkFilterDate);
            this.filterFlow.Controls.Add(this.dtpOrderDate);
            this.filterFlow.Controls.Add(this.btnSearch);
            this.filterFlow.Controls.Add(this.btnRefresh);
            this.filterFlow.Controls.Add(this.lblOrderCount);
            this.filterFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.filterFlow.WrapContents = false;

            this.lblKeyword.AutoSize = true;
            this.lblKeyword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKeyword.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.lblKeyword.Text = "Tìm kiếm:";
            this.lblKeyword.UseMnemonic = false;

            this.txtKeyword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKeyword.Margin = new System.Windows.Forms.Padding(0, 5, 14, 0);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(210, 25);
            this.txtKeyword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtKeyword_KeyDown);

            this.chkFilterDate.AutoSize = true;
            this.chkFilterDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkFilterDate.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.chkFilterDate.Name = "chkFilterDate";
            this.chkFilterDate.Text = "Lọc ngày:";
            this.chkFilterDate.UseVisualStyleBackColor = true;
            this.chkFilterDate.CheckedChanged += new System.EventHandler(this.chkFilterDate_CheckedChanged);

            this.dtpOrderDate.Enabled = false;
            this.dtpOrderDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpOrderDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOrderDate.Margin = new System.Windows.Forms.Padding(0, 5, 14, 0);
            this.dtpOrderDate.Name = "dtpOrderDate";
            this.dtpOrderDate.Size = new System.Drawing.Size(130, 25);

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(41, 100, 180);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Margin = new System.Windows.Forms.Padding(0, 2, 10, 0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(105, 32);
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 2, 16, 0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 32);
            this.btnRefresh.Text = "Tất cả / Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.lblOrderCount.AutoSize = true;
            this.lblOrderCount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblOrderCount.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblOrderCount.Margin = new System.Windows.Forms.Padding(0, 9, 0, 0);
            this.lblOrderCount.Name = "lblOrderCount";
            this.lblOrderCount.Text = "Tổng: 0 hóa đơn";
            this.lblOrderCount.UseMnemonic = false;

            // splitContainer
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitContainer.SplitterDistance = 290;
            this.splitContainer.SplitterWidth = 10;
            this.splitContainer.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);

            // panelOrders (Top - Orders master grid)
            this.panelOrders.BackColor = System.Drawing.Color.White;
            this.panelOrders.Controls.Add(this.dgvOrders);
            this.panelOrders.Controls.Add(this.lblOrdersTitle);
            this.panelOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelOrders.Padding = new System.Windows.Forms.Padding(14, 10, 14, 12);

            this.lblOrdersTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.lblOrdersTitle.Height = 28;
            this.lblOrdersTitle.Text = "DANH SÁCH HÓA ĐƠN (ORDERS)";
            this.lblOrdersTitle.UseMnemonic = false;

            this.dgvOrders.AllowUserToAddRows = false;
            this.dgvOrders.AllowUserToDeleteRows = false;
            this.dgvOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvOrders.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvOrders.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvOrders.ColumnHeadersHeight = 34;
            this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrders.EnableHeadersVisualStyles = false;
            this.dgvOrders.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvOrders.MultiSelect = false;
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.RowHeadersVisible = false;
            this.dgvOrders.RowTemplate.Height = 30;
            this.dgvOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.SelectionChanged += new System.EventHandler(this.dgvOrders_SelectionChanged);

            // panelOrderDetails (Bottom - OrderDetails grid)
            this.panelOrderDetails.BackColor = System.Drawing.Color.White;
            this.panelOrderDetails.Controls.Add(this.dgvOrderDetails);
            this.panelOrderDetails.Controls.Add(this.panelDetailHeader);
            this.panelOrderDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelOrderDetails.Padding = new System.Windows.Forms.Padding(14, 10, 14, 12);

            this.panelDetailHeader.Controls.Add(this.lblSelectedOrderInfo);
            this.panelDetailHeader.Controls.Add(this.lblOrderDetailTitle);
            this.panelDetailHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelDetailHeader.Height = 56;

            this.lblOrderDetailTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOrderDetailTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblOrderDetailTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.lblOrderDetailTitle.Height = 26;
            this.lblOrderDetailTitle.Text = "CHI TIẾT HÓA ĐƠN (ORDER DETAILS)";
            this.lblOrderDetailTitle.UseMnemonic = false;

            this.lblSelectedOrderInfo.AutoEllipsis = true;
            this.lblSelectedOrderInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelectedOrderInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblSelectedOrderInfo.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.lblSelectedOrderInfo.Name = "lblSelectedOrderInfo";
            this.lblSelectedOrderInfo.Text = "Chọn một hóa đơn ở bảng phía trên để xem chi tiết sản phẩm.";
            this.lblSelectedOrderInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSelectedOrderInfo.UseMnemonic = false;

            this.dgvOrderDetails.AllowUserToAddRows = false;
            this.dgvOrderDetails.AllowUserToDeleteRows = false;
            this.dgvOrderDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrderDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvOrderDetails.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvOrderDetails.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvOrderDetails.ColumnHeadersHeight = 34;
            this.dgvOrderDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvOrderDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrderDetails.EnableHeadersVisualStyles = false;
            this.dgvOrderDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvOrderDetails.MultiSelect = false;
            this.dgvOrderDetails.Name = "dgvOrderDetails";
            this.dgvOrderDetails.ReadOnly = true;
            this.dgvOrderDetails.RowHeadersVisible = false;
            this.dgvOrderDetails.RowTemplate.Height = 30;
            this.dgvOrderDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.splitContainer.Panel1.Controls.Add(this.panelOrders);
            this.splitContainer.Panel2.Controls.Add(this.panelOrderDetails);

            // FormOrders
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1026, 636);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.panelTopFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FormOrders";
            this.Padding = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.Text = "Danh sách Hóa đơn & Chi tiết";
            this.Load += new System.EventHandler(this.FormOrders_Load);

            this.panelTopFilter.ResumeLayout(false);
            this.filterFlow.ResumeLayout(false);
            this.filterFlow.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.panelOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.panelOrderDetails.ResumeLayout(false);
            this.panelDetailHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
