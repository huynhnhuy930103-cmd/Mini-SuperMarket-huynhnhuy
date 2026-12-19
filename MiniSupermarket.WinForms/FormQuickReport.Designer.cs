namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTopFilter;
        private System.Windows.Forms.FlowLayoutPanel filterFlow;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpReportDate;
        private System.Windows.Forms.Button btnRunReport;
        private System.Windows.Forms.Label lblHint;

        private System.Windows.Forms.TableLayoutPanel panelKpiCards;
        private System.Windows.Forms.Panel cardOrders;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Panel cardRevenue;
        private System.Windows.Forms.Label lblRevenueTitle;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Panel cardBestSeller;
        private System.Windows.Forms.Label lblBestSellerTitle;
        private System.Windows.Forms.Label lblBestSeller;

        private System.Windows.Forms.Panel panelGridContainer;
        private System.Windows.Forms.Label lblOrdersList;
        private System.Windows.Forms.DataGridView dgvOrders;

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
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpReportDate = new System.Windows.Forms.DateTimePicker();
            this.btnRunReport = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();

            this.panelKpiCards = new System.Windows.Forms.TableLayoutPanel();
            this.cardOrders = new System.Windows.Forms.Panel();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.cardRevenue = new System.Windows.Forms.Panel();
            this.lblRevenueTitle = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.cardBestSeller = new System.Windows.Forms.Panel();
            this.lblBestSellerTitle = new System.Windows.Forms.Label();
            this.lblBestSeller = new System.Windows.Forms.Label();

            this.panelGridContainer = new System.Windows.Forms.Panel();
            this.lblOrdersList = new System.Windows.Forms.Label();
            this.dgvOrders = new System.Windows.Forms.DataGridView();

            this.panelTopFilter.SuspendLayout();
            this.filterFlow.SuspendLayout();
            this.panelKpiCards.SuspendLayout();
            this.cardOrders.SuspendLayout();
            this.cardRevenue.SuspendLayout();
            this.cardBestSeller.SuspendLayout();
            this.panelGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.SuspendLayout();

            // panelTopFilter
            this.panelTopFilter.BackColor = System.Drawing.Color.White;
            this.panelTopFilter.Controls.Add(this.filterFlow);
            this.panelTopFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopFilter.Height = 62;
            this.panelTopFilter.Padding = new System.Windows.Forms.Padding(14, 12, 14, 10);

            this.filterFlow.Controls.Add(this.lblDate);
            this.filterFlow.Controls.Add(this.dtpReportDate);
            this.filterFlow.Controls.Add(this.btnRunReport);
            this.filterFlow.Controls.Add(this.lblHint);
            this.filterFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.filterFlow.WrapContents = false;

            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDate.Margin = new System.Windows.Forms.Padding(0, 8, 12, 0);
            this.lblDate.Text = "Chọn ngày báo cáo:";
            this.lblDate.UseMnemonic = false;

            this.dtpReportDate.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpReportDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReportDate.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this.dtpReportDate.Name = "dtpReportDate";
            this.dtpReportDate.Size = new System.Drawing.Size(165, 28);

            this.btnRunReport.BackColor = System.Drawing.Color.FromArgb(41, 100, 180);
            this.btnRunReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRunReport.FlatAppearance.BorderSize = 0;
            this.btnRunReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRunReport.ForeColor = System.Drawing.Color.White;
            this.btnRunReport.Margin = new System.Windows.Forms.Padding(0, 2, 18, 0);
            this.btnRunReport.Name = "btnRunReport";
            this.btnRunReport.Size = new System.Drawing.Size(145, 34);
            this.btnRunReport.Text = "Xem báo cáo";
            this.btnRunReport.UseVisualStyleBackColor = false;
            this.btnRunReport.Click += new System.EventHandler(this.btnRunReport_Click);

            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblHint.Text = "(Dữ liệu mẫu có sẵn từ ngày 01/12/2026 đến 15/12/2026)";
            this.lblHint.UseMnemonic = false;

            // panelKpiCards (3 KPI Cards)
            this.panelKpiCards.ColumnCount = 3;
            this.panelKpiCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.panelKpiCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.panelKpiCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.panelKpiCards.Controls.Add(this.cardOrders, 0, 0);
            this.panelKpiCards.Controls.Add(this.cardRevenue, 1, 0);
            this.panelKpiCards.Controls.Add(this.cardBestSeller, 2, 0);
            this.panelKpiCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelKpiCards.Height = 148;
            this.panelKpiCards.Padding = new System.Windows.Forms.Padding(0, 12, 0, 12);
            this.panelKpiCards.RowCount = 1;
            this.panelKpiCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // cardOrders
            this.cardOrders.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.cardOrders.Controls.Add(this.lblTotalOrders);
            this.cardOrders.Controls.Add(this.lblOrdersTitle);
            this.cardOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardOrders.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cardOrders.Padding = new System.Windows.Forms.Padding(18);

            this.lblOrdersTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.lblOrdersTitle.Height = 26;
            this.lblOrdersTitle.Text = "TỔNG SỐ HÓA ĐƠN";
            this.lblOrdersTitle.UseMnemonic = false;

            this.lblTotalOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalOrders.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblTotalOrders.ForeColor = System.Drawing.Color.White;
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Text = "0";
            this.lblTotalOrders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotalOrders.UseMnemonic = false;

            // cardRevenue
            this.cardRevenue.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.cardRevenue.Controls.Add(this.lblTotalRevenue);
            this.cardRevenue.Controls.Add(this.lblRevenueTitle);
            this.cardRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRevenue.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.cardRevenue.Padding = new System.Windows.Forms.Padding(18);

            this.lblRevenueTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.lblRevenueTitle.Height = 26;
            this.lblRevenueTitle.Text = "TỔNG DOANH THU";
            this.lblRevenueTitle.UseMnemonic = false;

            this.lblTotalRevenue.AutoEllipsis = true;
            this.lblTotalRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.White;
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Text = "0 đ";
            this.lblTotalRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotalRevenue.UseMnemonic = false;

            // cardBestSeller
            this.cardBestSeller.BackColor = System.Drawing.Color.FromArgb(234, 88, 12);
            this.cardBestSeller.Controls.Add(this.lblBestSeller);
            this.cardBestSeller.Controls.Add(this.lblBestSellerTitle);
            this.cardBestSeller.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardBestSeller.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.cardBestSeller.Padding = new System.Windows.Forms.Padding(18);

            this.lblBestSellerTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBestSellerTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBestSellerTitle.ForeColor = System.Drawing.Color.FromArgb(255, 237, 213);
            this.lblBestSellerTitle.Height = 26;
            this.lblBestSellerTitle.Text = "MẶT HÀNG BÁN CHẠY NHẤT";
            this.lblBestSellerTitle.UseMnemonic = false;

            this.lblBestSeller.AutoEllipsis = true;
            this.lblBestSeller.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBestSeller.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblBestSeller.ForeColor = System.Drawing.Color.White;
            this.lblBestSeller.Name = "lblBestSeller";
            this.lblBestSeller.Text = "Chưa có dữ liệu";
            this.lblBestSeller.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBestSeller.UseMnemonic = false;

            // panelGridContainer
            this.panelGridContainer.BackColor = System.Drawing.Color.White;
            this.panelGridContainer.Controls.Add(this.dgvOrders);
            this.panelGridContainer.Controls.Add(this.lblOrdersList);
            this.panelGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGridContainer.Padding = new System.Windows.Forms.Padding(14);

            this.lblOrdersList.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOrdersList.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblOrdersList.ForeColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.lblOrdersList.Height = 30;
            this.lblOrdersList.Text = "CHI TIẾT CÁC HÓA ĐƠN TRONG NGÀY";
            this.lblOrdersList.UseMnemonic = false;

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

            // FormQuickReport
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1026, 636);
            this.Controls.Add(this.panelGridContainer);
            this.Controls.Add(this.panelKpiCards);
            this.Controls.Add(this.panelTopFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FormQuickReport";
            this.Text = "Báo cáo Doanh thu nhanh";
            this.Load += new System.EventHandler(this.FormQuickReport_Load);

            this.panelTopFilter.ResumeLayout(false);
            this.filterFlow.ResumeLayout(false);
            this.filterFlow.PerformLayout();
            this.panelKpiCards.ResumeLayout(false);
            this.cardOrders.ResumeLayout(false);
            this.cardRevenue.ResumeLayout(false);
            this.cardBestSeller.ResumeLayout(false);
            this.panelGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
