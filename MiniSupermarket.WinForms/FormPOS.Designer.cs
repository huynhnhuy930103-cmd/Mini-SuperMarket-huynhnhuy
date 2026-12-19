namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelBarcodeBar;
        private System.Windows.Forms.TableLayoutPanel barcodeLayout;
        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Button btnAddBarcode;
        private System.Windows.Forms.DataGridView dgvCart;

        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelRightBody;
        private System.Windows.Forms.Panel panelRightButtons;
        private System.Windows.Forms.TableLayoutPanel phoneLayout;
        private System.Windows.Forms.TableLayoutPanel changeLayout;
        private System.Windows.Forms.Label lblCustomerTitle;
        private System.Windows.Forms.Label lblCustomerPhone;
        private System.Windows.Forms.TextBox txtCustomerPhone;
        private System.Windows.Forms.Button btnLookupCustomer;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Panel panelTotalBox;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label lblCashReceived;
        private System.Windows.Forms.TextBox txtCashReceived;
        private System.Windows.Forms.Label lblChangeCaption;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.ComboBox cboPaymentMethod;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Button btnClearCart;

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
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.panelBarcodeBar = new System.Windows.Forms.Panel();
            this.barcodeLayout = new System.Windows.Forms.TableLayoutPanel();
            this.btnAddBarcode = new System.Windows.Forms.Button();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.lblBarcode = new System.Windows.Forms.Label();

            this.panelRight = new System.Windows.Forms.Panel();
            this.panelRightBody = new System.Windows.Forms.Panel();
            this.panelRightButtons = new System.Windows.Forms.Panel();
            this.phoneLayout = new System.Windows.Forms.TableLayoutPanel();
            this.changeLayout = new System.Windows.Forms.TableLayoutPanel();

            this.btnClearCart = new System.Windows.Forms.Button();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.cboPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.lblChangeCaption = new System.Windows.Forms.Label();
            this.txtCashReceived = new System.Windows.Forms.TextBox();
            this.lblCashReceived = new System.Windows.Forms.Label();
            this.panelTotalBox = new System.Windows.Forms.Panel();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.btnLookupCustomer = new System.Windows.Forms.Button();
            this.txtCustomerPhone = new System.Windows.Forms.TextBox();
            this.lblCustomerPhone = new System.Windows.Forms.Label();
            this.lblCustomerTitle = new System.Windows.Forms.Label();

            this.mainLayout.SuspendLayout();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.panelBarcodeBar.SuspendLayout();
            this.barcodeLayout.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.panelRightBody.SuspendLayout();
            this.panelRightButtons.SuspendLayout();
            this.phoneLayout.SuspendLayout();
            this.changeLayout.SuspendLayout();
            this.panelTotalBox.SuspendLayout();
            this.SuspendLayout();

            // mainLayout (62% Left - 38% Right so right payment panel has generous room)
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.mainLayout.Controls.Add(this.panelLeft, 0, 0);
            this.mainLayout.Controls.Add(this.panelRight, 1, 0);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.RowCount = 1;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // panelLeft
            this.panelLeft.BackColor = System.Drawing.Color.White;
            this.panelLeft.Controls.Add(this.dgvCart);
            this.panelLeft.Controls.Add(this.panelBarcodeBar);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLeft.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Padding = new System.Windows.Forms.Padding(12);

            // panelBarcodeBar
            this.panelBarcodeBar.Controls.Add(this.barcodeLayout);
            this.panelBarcodeBar.Controls.Add(this.lblBarcode);
            this.panelBarcodeBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBarcodeBar.Height = 72;
            this.panelBarcodeBar.Name = "panelBarcodeBar";
            this.panelBarcodeBar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);

            // lblBarcode
            this.lblBarcode.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBarcode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBarcode.ForeColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.lblBarcode.Height = 26;
            this.lblBarcode.Name = "lblBarcode";
            this.lblBarcode.Text = "Quét / Nhập mã vạch (VD: SF0001, SF0013) rồi nhấn Enter:";
            this.lblBarcode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBarcode.UseMnemonic = false;

            // barcodeLayout
            this.barcodeLayout.ColumnCount = 2;
            this.barcodeLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.barcodeLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.barcodeLayout.Controls.Add(this.txtBarcode, 0, 0);
            this.barcodeLayout.Controls.Add(this.btnAddBarcode, 1, 0);
            this.barcodeLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.barcodeLayout.Name = "barcodeLayout";
            this.barcodeLayout.RowCount = 1;
            this.barcodeLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // txtBarcode
            this.txtBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBarcode.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtBarcode.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);

            // btnAddBarcode
            this.btnAddBarcode.BackColor = System.Drawing.Color.FromArgb(41, 100, 180);
            this.btnAddBarcode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddBarcode.FlatAppearance.BorderSize = 0;
            this.btnAddBarcode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBarcode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddBarcode.ForeColor = System.Drawing.Color.White;
            this.btnAddBarcode.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btnAddBarcode.Name = "btnAddBarcode";
            this.btnAddBarcode.Text = "Thêm vào giỏ";
            this.btnAddBarcode.UseVisualStyleBackColor = false;
            this.btnAddBarcode.Click += new System.EventHandler(this.btnAddBarcode_Click);

            // dgvCart
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.BackgroundColor = System.Drawing.Color.White;
            this.dgvCart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvCart.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvCart.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dgvCart.ColumnHeadersHeight = 34;
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCart.EnableHeadersVisualStyles = false;
            this.dgvCart.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvCart.MultiSelect = false;
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.RowTemplate.Height = 30;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // panelRight
            this.panelRight.BackColor = System.Drawing.Color.White;
            this.panelRight.Controls.Add(this.panelRightBody);
            this.panelRight.Controls.Add(this.panelRightButtons);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Padding = new System.Windows.Forms.Padding(16);

            // panelRightBody (Dock Fill, controls stacked top-down via Dock=Top)
            this.panelRightBody.AutoScroll = true;
            this.panelRightBody.Controls.Add(this.changeLayout);
            this.panelRightBody.Controls.Add(Spacer(12));
            this.panelRightBody.Controls.Add(this.txtCashReceived);
            this.panelRightBody.Controls.Add(this.lblCashReceived);
            this.panelRightBody.Controls.Add(Spacer(8));
            this.panelRightBody.Controls.Add(this.cboPaymentMethod);
            this.panelRightBody.Controls.Add(this.lblPaymentMethod);
            this.panelRightBody.Controls.Add(Spacer(12));
            this.panelRightBody.Controls.Add(this.panelTotalBox);
            this.panelRightBody.Controls.Add(Spacer(12));
            this.panelRightBody.Controls.Add(this.lblCustomerName);
            this.panelRightBody.Controls.Add(Spacer(6));
            this.panelRightBody.Controls.Add(this.phoneLayout);
            this.panelRightBody.Controls.Add(this.lblCustomerPhone);
            this.panelRightBody.Controls.Add(Spacer(6));
            this.panelRightBody.Controls.Add(this.lblCustomerTitle);
            this.panelRightBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRightBody.Name = "panelRightBody";

            // lblCustomerTitle
            this.lblCustomerTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCustomerTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomerTitle.ForeColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.lblCustomerTitle.Height = 28;
            this.lblCustomerTitle.Name = "lblCustomerTitle";
            this.lblCustomerTitle.Text = "THÔNG TIN KHÁCH HÀNG & THANH TOÁN";
            this.lblCustomerTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCustomerTitle.UseMnemonic = false;

            // lblCustomerPhone
            this.lblCustomerPhone.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCustomerPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCustomerPhone.Height = 24;
            this.lblCustomerPhone.Name = "lblCustomerPhone";
            this.lblCustomerPhone.Text = "SĐT khách hàng thân thiết (để tích điểm):";
            this.lblCustomerPhone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCustomerPhone.UseMnemonic = false;

            // phoneLayout
            this.phoneLayout.ColumnCount = 2;
            this.phoneLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.phoneLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.phoneLayout.Controls.Add(this.txtCustomerPhone, 0, 0);
            this.phoneLayout.Controls.Add(this.btnLookupCustomer, 1, 0);
            this.phoneLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.phoneLayout.Height = 34;
            this.phoneLayout.Name = "phoneLayout";
            this.phoneLayout.RowCount = 1;
            this.phoneLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // txtCustomerPhone
            this.txtCustomerPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCustomerPhone.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtCustomerPhone.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);
            this.txtCustomerPhone.Name = "txtCustomerPhone";
            this.txtCustomerPhone.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCustomerPhone_KeyDown);

            // btnLookupCustomer
            this.btnLookupCustomer.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnLookupCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLookupCustomer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLookupCustomer.FlatAppearance.BorderSize = 0;
            this.btnLookupCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLookupCustomer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLookupCustomer.ForeColor = System.Drawing.Color.White;
            this.btnLookupCustomer.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.btnLookupCustomer.Name = "btnLookupCustomer";
            this.btnLookupCustomer.Text = "Tra cứu";
            this.btnLookupCustomer.UseVisualStyleBackColor = false;
            this.btnLookupCustomer.Click += new System.EventHandler(this.btnLookupCustomer_Click);

            // lblCustomerName
            this.lblCustomerName.AutoEllipsis = true;
            this.lblCustomerName.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblCustomerName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCustomerName.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.lblCustomerName.Height = 36;
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Padding = new System.Windows.Forms.Padding(10, 0, 8, 0);
            this.lblCustomerName.Text = "Khách vãng lai";
            this.lblCustomerName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCustomerName.UseMnemonic = false;

            // panelTotalBox
            this.panelTotalBox.BackColor = System.Drawing.Color.FromArgb(24, 30, 48);
            this.panelTotalBox.Controls.Add(this.lblTotalAmount);
            this.panelTotalBox.Controls.Add(this.lblTotalCaption);
            this.panelTotalBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTotalBox.Height = 96;
            this.panelTotalBox.Name = "panelTotalBox";
            this.panelTotalBox.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);

            // lblTotalCaption
            this.lblTotalCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblTotalCaption.Height = 24;
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Text = "TỔNG TIỀN THANH TOÁN:";
            this.lblTotalCaption.UseMnemonic = false;

            // lblTotalAmount
            this.lblTotalAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Text = "0 đ";
            this.lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTotalAmount.UseMnemonic = false;

            // lblPaymentMethod
            this.lblPaymentMethod.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPaymentMethod.Height = 24;
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Text = "Phương thức thanh toán:";
            this.lblPaymentMethod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPaymentMethod.UseMnemonic = false;

            // cboPaymentMethod
            this.cboPaymentMethod.Dock = System.Windows.Forms.DockStyle.Top;
            this.cboPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboPaymentMethod.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ ngân hàng" });
            this.cboPaymentMethod.Name = "cboPaymentMethod";

            // lblCashReceived
            this.lblCashReceived.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCashReceived.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCashReceived.Height = 24;
            this.lblCashReceived.Name = "lblCashReceived";
            this.lblCashReceived.Text = "Tiền khách đưa (VNĐ):";
            this.lblCashReceived.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCashReceived.UseMnemonic = false;

            // txtCashReceived
            this.txtCashReceived.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtCashReceived.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.txtCashReceived.Name = "txtCashReceived";
            this.txtCashReceived.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtCashReceived.TextChanged += new System.EventHandler(this.txtCashReceived_TextChanged);

            // changeLayout
            this.changeLayout.ColumnCount = 2;
            this.changeLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.changeLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.changeLayout.Controls.Add(this.lblChangeCaption, 0, 0);
            this.changeLayout.Controls.Add(this.lblChange, 1, 0);
            this.changeLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.changeLayout.Height = 36;
            this.changeLayout.Name = "changeLayout";
            this.changeLayout.RowCount = 1;
            this.changeLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // lblChangeCaption
            this.lblChangeCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChangeCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChangeCaption.Name = "lblChangeCaption";
            this.lblChangeCaption.Text = "Tiền thừa trả khách:";
            this.lblChangeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChangeCaption.UseMnemonic = false;

            // lblChange
            this.lblChange.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblChange.ForeColor = System.Drawing.Color.Black;
            this.lblChange.Name = "lblChange";
            this.lblChange.Text = "0 đ";
            this.lblChange.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblChange.UseMnemonic = false;

            // panelRightButtons (Dock Bottom)
            this.panelRightButtons.Controls.Add(this.btnCheckout);
            this.panelRightButtons.Controls.Add(Spacer(10));
            this.panelRightButtons.Controls.Add(this.btnClearCart);
            this.panelRightButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelRightButtons.Height = 104;
            this.panelRightButtons.Name = "panelRightButtons";

            // btnCheckout
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnCheckout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheckout.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCheckout.ForeColor = System.Drawing.Color.White;
            this.btnCheckout.Height = 50;
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Text = "THANH TOÁN (F9)";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);

            // btnClearCart
            this.btnClearCart.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnClearCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearCart.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnClearCart.FlatAppearance.BorderSize = 0;
            this.btnClearCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearCart.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnClearCart.ForeColor = System.Drawing.Color.White;
            this.btnClearCart.Height = 42;
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Text = "HỦY GIỎ HÀNG";
            this.btnClearCart.UseVisualStyleBackColor = false;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);

            // FormPOS
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 247);
            this.ClientSize = new System.Drawing.Size(1026, 636);
            this.Controls.Add(this.mainLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.KeyPreview = true;
            this.Name = "FormPOS";
            this.Text = "Bán hàng Quầy POS";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormPOS_KeyDown);

            this.mainLayout.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.panelBarcodeBar.ResumeLayout(false);
            this.barcodeLayout.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.panelRightBody.ResumeLayout(false);
            this.panelRightButtons.ResumeLayout(false);
            this.phoneLayout.ResumeLayout(false);
            this.changeLayout.ResumeLayout(false);
            this.panelTotalBox.ResumeLayout(false);
            this.ResumeLayout(false);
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
