namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelSearchBar;
        private System.Windows.Forms.FlowLayoutPanel searchFlow;
        private System.Windows.Forms.Label lblSearchBarcode;
        private System.Windows.Forms.TextBox txtSearchBarcode;
        private System.Windows.Forms.Label lblFilterCategory;
        private System.Windows.Forms.ComboBox cboFilterCategory;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnResetFilter;

        private System.Windows.Forms.TableLayoutPanel contentLayout;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.DataGridView dgvProducts;

        private System.Windows.Forms.Panel panelDetails;
        private System.Windows.Forms.Panel panelDetailsBody;
        private System.Windows.Forms.TableLayoutPanel btnRow1;
        private System.Windows.Forms.TableLayoutPanel btnRow2;
        private System.Windows.Forms.Label lblDetailTitle;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown nudPrice;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown nudStock;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;

        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;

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
            this.panelSearchBar = new System.Windows.Forms.Panel();
            this.searchFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearchBarcode = new System.Windows.Forms.Label();
            this.txtSearchBarcode = new System.Windows.Forms.TextBox();
            this.lblFilterCategory = new System.Windows.Forms.Label();
            this.cboFilterCategory = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnResetFilter = new System.Windows.Forms.Button();

            this.contentLayout = new System.Windows.Forms.TableLayoutPanel();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dgvProducts = new System.Windows.Forms.DataGridView();

            this.panelDetails = new System.Windows.Forms.Panel();
            this.panelDetailsBody = new System.Windows.Forms.Panel();
            this.btnRow1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnRow2 = new System.Windows.Forms.TableLayoutPanel();

            this.lblDetailTitle = new System.Windows.Forms.Label();
            this.lblId = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblBarcode = new System.Windows.Forms.Label();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.lblProductName = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.nudPrice = new System.Windows.Forms.NumericUpDown();
            this.lblStock = new System.Windows.Forms.Label();
            this.nudStock = new System.Windows.Forms.NumericUpDown();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.panelSearchBar.SuspendLayout();
            this.searchFlow.SuspendLayout();
            this.contentLayout.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.panelDetails.SuspendLayout();
            this.panelDetailsBody.SuspendLayout();
            this.btnRow1.SuspendLayout();
            this.btnRow2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
            this.SuspendLayout();

            // panelSearchBar
            this.panelSearchBar.BackColor = System.Drawing.Color.White;
            this.panelSearchBar.Controls.Add(this.searchFlow);
            this.panelSearchBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearchBar.Height = 58;
            this.panelSearchBar.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);

            this.searchFlow.Controls.Add(this.lblSearchBarcode);
            this.searchFlow.Controls.Add(this.txtSearchBarcode);
            this.searchFlow.Controls.Add(this.lblFilterCategory);
            this.searchFlow.Controls.Add(this.cboFilterCategory);
            this.searchFlow.Controls.Add(this.btnSearch);
            this.searchFlow.Controls.Add(this.btnResetFilter);
            this.searchFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.searchFlow.WrapContents = false;

            this.lblSearchBarcode.AutoSize = true;
            this.lblSearchBarcode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearchBarcode.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.lblSearchBarcode.Text = "Tìm mã vạch / tên:";
            this.lblSearchBarcode.UseMnemonic = false;

            this.txtSearchBarcode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearchBarcode.Margin = new System.Windows.Forms.Padding(0, 5, 18, 0);
            this.txtSearchBarcode.Name = "txtSearchBarcode";
            this.txtSearchBarcode.Size = new System.Drawing.Size(210, 26);

            this.lblFilterCategory.AutoSize = true;
            this.lblFilterCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFilterCategory.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.lblFilterCategory.Text = "Lọc nhóm hàng:";
            this.lblFilterCategory.UseMnemonic = false;

            this.cboFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFilterCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboFilterCategory.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this.cboFilterCategory.Name = "cboFilterCategory";
            this.cboFilterCategory.Size = new System.Drawing.Size(230, 26);

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(41, 100, 180);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Margin = new System.Windows.Forms.Padding(0, 3, 10, 0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 32);
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.btnResetFilter.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnResetFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetFilter.FlatAppearance.BorderSize = 0;
            this.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnResetFilter.ForeColor = System.Drawing.Color.White;
            this.btnResetFilter.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new System.Drawing.Size(96, 32);
            this.btnResetFilter.Text = "Tất cả";
            this.btnResetFilter.UseVisualStyleBackColor = false;
            this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);

            // contentLayout (68% Grid - 32% Details)
            this.contentLayout.ColumnCount = 2;
            this.contentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.contentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.contentLayout.Controls.Add(this.panelGrid, 0, 0);
            this.contentLayout.Controls.Add(this.panelDetails, 1, 0);
            this.contentLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentLayout.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.contentLayout.RowCount = 1;
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // panelGrid
            this.panelGrid.BackColor = System.Drawing.Color.White;
            this.panelGrid.Controls.Add(this.dgvProducts);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.panelGrid.Padding = new System.Windows.Forms.Padding(12);

            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvProducts.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvProducts.ColumnHeadersHeight = 36;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.EnableHeadersVisualStyles = false;
            this.dgvProducts.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.RowTemplate.Height = 30;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);

            // panelDetails
            this.panelDetails.BackColor = System.Drawing.Color.White;
            this.panelDetails.Controls.Add(this.panelDetailsBody);
            this.panelDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetails.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.panelDetails.Padding = new System.Windows.Forms.Padding(16);

            // panelDetailsBody (reverse add order because Dock=Top stacks newest on top)
            this.panelDetailsBody.AutoScroll = true;
            this.panelDetailsBody.Controls.Add(this.btnDelete);
            this.panelDetailsBody.Controls.Add(Spacer(8));
            this.panelDetailsBody.Controls.Add(this.btnRow2);
            this.panelDetailsBody.Controls.Add(Spacer(8));
            this.panelDetailsBody.Controls.Add(this.btnRow1);
            this.panelDetailsBody.Controls.Add(Spacer(16));
            this.panelDetailsBody.Controls.Add(this.cboCategory);
            this.panelDetailsBody.Controls.Add(this.lblCategory);
            this.panelDetailsBody.Controls.Add(Spacer(8));
            this.panelDetailsBody.Controls.Add(this.nudStock);
            this.panelDetailsBody.Controls.Add(this.lblStock);
            this.panelDetailsBody.Controls.Add(Spacer(8));
            this.panelDetailsBody.Controls.Add(this.nudPrice);
            this.panelDetailsBody.Controls.Add(this.lblPrice);
            this.panelDetailsBody.Controls.Add(Spacer(8));
            this.panelDetailsBody.Controls.Add(this.txtProductName);
            this.panelDetailsBody.Controls.Add(this.lblProductName);
            this.panelDetailsBody.Controls.Add(Spacer(8));
            this.panelDetailsBody.Controls.Add(this.txtBarcode);
            this.panelDetailsBody.Controls.Add(this.lblBarcode);
            this.panelDetailsBody.Controls.Add(Spacer(8));
            this.panelDetailsBody.Controls.Add(this.txtId);
            this.panelDetailsBody.Controls.Add(this.lblId);
            this.panelDetailsBody.Controls.Add(Spacer(6));
            this.panelDetailsBody.Controls.Add(this.lblDetailTitle);
            this.panelDetailsBody.Dock = System.Windows.Forms.DockStyle.Fill;

            this.lblDetailTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetailTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDetailTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.lblDetailTitle.Height = 28;
            this.lblDetailTitle.Text = "CHI TIẾT SẢN PHẨM";
            this.lblDetailTitle.UseMnemonic = false;

            this.ConfigureFieldLabel(this.lblId, "Mã sản phẩm (ID):");
            this.txtId.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtId.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;

            this.ConfigureFieldLabel(this.lblBarcode, "Mã vạch (Barcode):");
            this.txtBarcode.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtBarcode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBarcode.Name = "txtBarcode";

            this.ConfigureFieldLabel(this.lblProductName, "Tên sản phẩm:");
            this.txtProductName.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtProductName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtProductName.Name = "txtProductName";

            this.ConfigureFieldLabel(this.lblPrice, "Đơn giá (VNĐ):");
            this.nudPrice.DecimalPlaces = 0;
            this.nudPrice.Dock = System.Windows.Forms.DockStyle.Top;
            this.nudPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudPrice.Increment = 1000;
            this.nudPrice.Maximum = 999999999;
            this.nudPrice.Minimum = 0;
            this.nudPrice.Name = "nudPrice";
            this.nudPrice.ThousandsSeparator = true;

            this.ConfigureFieldLabel(this.lblStock, "Số lượng tồn kho:");
            this.nudStock.Dock = System.Windows.Forms.DockStyle.Top;
            this.nudStock.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudStock.Maximum = 1000000;
            this.nudStock.Minimum = 0;
            this.nudStock.Name = "nudStock";

            this.ConfigureFieldLabel(this.lblCategory, "Nhóm hàng (Danh mục):");
            this.cboCategory.Dock = System.Windows.Forms.DockStyle.Top;
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCategory.Name = "cboCategory";

            // Button rows (50% / 50%)
            this.btnRow1.ColumnCount = 2;
            this.btnRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.btnRow1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.btnRow1.Controls.Add(this.btnLoad, 0, 0);
            this.btnRow1.Controls.Add(this.btnClear, 1, 0);
            this.btnRow1.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRow1.Height = 38;
            this.btnRow1.RowCount = 1;
            this.btnRow1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.btnRow2.ColumnCount = 2;
            this.btnRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.btnRow2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.btnRow2.Controls.Add(this.btnAdd, 0, 0);
            this.btnRow2.Controls.Add(this.btnUpdate, 1, 0);
            this.btnRow2.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRow2.Height = 38;
            this.btnRow2.RowCount = 1;
            this.btnRow2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.ConfigureActionButton(this.btnLoad, "btnLoad", "Tải danh sách", System.Drawing.Color.FromArgb(51, 65, 85), new System.Windows.Forms.Padding(0, 0, 4, 0));
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);

            this.ConfigureActionButton(this.btnClear, "btnClear", "Làm mới", System.Drawing.Color.FromArgb(100, 116, 139), new System.Windows.Forms.Padding(4, 0, 0, 0));
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.ConfigureActionButton(this.btnAdd, "btnAdd", "Thêm mới", System.Drawing.Color.FromArgb(22, 163, 74), new System.Windows.Forms.Padding(0, 0, 4, 0));
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.ConfigureActionButton(this.btnUpdate, "btnUpdate", "Cập nhật", System.Drawing.Color.FromArgb(41, 100, 180), new System.Windows.Forms.Padding(4, 0, 0, 0));
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.ConfigureActionButton(this.btnDelete, "btnDelete", "Xóa sản phẩm", System.Drawing.Color.FromArgb(220, 38, 38), new System.Windows.Forms.Padding(0));
            this.btnDelete.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDelete.Height = 38;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // FormProductManagement
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1026, 636);
            this.Controls.Add(this.contentLayout);
            this.Controls.Add(this.panelSearchBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FormProductManagement";
            this.Text = "Quản lý Sản phẩm & Kho hàng";
            this.Load += new System.EventHandler(this.FormProductManagement_Load);

            this.panelSearchBar.ResumeLayout(false);
            this.searchFlow.ResumeLayout(false);
            this.searchFlow.PerformLayout();
            this.contentLayout.ResumeLayout(false);
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.panelDetails.ResumeLayout(false);
            this.panelDetailsBody.ResumeLayout(false);
            this.btnRow1.ResumeLayout(false);
            this.btnRow2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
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

        private void ConfigureActionButton(System.Windows.Forms.Button btn, string name, string text, System.Drawing.Color color, System.Windows.Forms.Padding margin)
        {
            btn.BackColor = color;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.Dock = System.Windows.Forms.DockStyle.Fill;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btn.ForeColor = System.Drawing.Color.White;
            btn.Margin = margin;
            btn.Name = name;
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
