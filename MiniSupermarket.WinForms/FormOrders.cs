using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrders : Form
    {
        private bool _isBindingOrders;
        private int _detailRequestVersion;

        public FormOrders()
        {
            InitializeComponent();
            dtpOrderDate.Value = DateTime.Today;
            SetupOrdersGrid();
            SetupOrderDetailsGrid();
        }

        private void SetupOrdersGrid()
        {
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.Columns.Clear();

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OrderId",
                HeaderText = "ID",
                Width = 55,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OrderCode",
                HeaderText = "Mã hóa đơn",
                Width = 155
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OrderDate",
                HeaderText = "Thời gian",
                Width = 135,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CustomerName",
                HeaderText = "Khách hàng",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                MinimumWidth = 130
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CashierName",
                HeaderText = "Thu ngân",
                Width = 100
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalItems",
                HeaderText = "Số SP",
                Width = 62,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalAmount",
                HeaderText = "Tổng tiền",
                Width = 105,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DiscountAmount",
                HeaderText = "Giảm giá",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FinalAmount",
                HeaderText = "Thành tiền",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) }
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PaymentMethod",
                HeaderText = "Thanh toán",
                Width = 105
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Status",
                HeaderText = "Trạng thái",
                Width = 90
            });
        }

        private void SetupOrderDetailsGrid()
        {
            dgvOrderDetails.AutoGenerateColumns = false;
            dgvOrderDetails.Columns.Clear();

            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OrderDetailId",
                HeaderText = "CT ID",
                Width = 65,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductId",
                HeaderText = "Mã SP",
                Width = 70,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Barcode",
                HeaderText = "Mã vạch",
                Width = 120
            });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Tên sản phẩm",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn giá",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Số lượng",
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvOrderDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SubTotal",
                HeaderText = "Thành tiền",
                Width = 135,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) }
            });
        }

        private async void FormOrders_Load(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private void chkFilterDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpOrderDate.Enabled = chkFilterDate.Checked;
        }

        private async void txtKeyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LoadOrdersAsync();
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            txtKeyword.Clear();
            chkFilterDate.Checked = false;
            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                btnSearch.Enabled = false;
                btnRefresh.Enabled = false;

                List<string> queryParams = new List<string>();
                string keyword = txtKeyword.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                {
                    queryParams.Add("keyword=" + Uri.EscapeDataString(keyword));
                }
                if (chkFilterDate.Checked)
                {
                    queryParams.Add("date=" + dtpOrderDate.Value.ToString("yyyy-MM-dd"));
                }

                string url = queryParams.Count > 0
                    ? "orders?" + string.Join("&", queryParams)
                    : "orders";

                HttpResponseMessage response = await ApiClientService.Client.GetAsync(url);
                if (IsDisposed)
                {
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    string err = await ApiClientService.ReadErrorMessageAsync(response, "Không tải được danh sách hóa đơn!");
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<OrderDto> orders = await response.Content.ReadFromJsonAsync<List<OrderDto>>() ?? new List<OrderDto>();
                if (IsDisposed)
                {
                    return;
                }

                _isBindingOrders = true;
                dgvOrders.DataSource = orders;
                _isBindingOrders = false;

                lblOrderCount.Text = string.Format("Tổng: {0} hóa đơn", orders.Count);

                if (orders.Count > 0)
                {
                    dgvOrders.Rows[0].Selected = true;
                    await LoadOrderDetailsAsync(orders[0].OrderId);
                }
                else
                {
                    ClearOrderDetails("Không có hóa đơn phù hợp.");
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _isBindingOrders = false;
                if (!IsDisposed)
                {
                    btnSearch.Enabled = true;
                    btnRefresh.Enabled = true;
                }
            }
        }

        private async void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (_isBindingOrders || dgvOrders.CurrentRow == null)
            {
                return;
            }

            OrderDto selectedOrder = dgvOrders.CurrentRow.DataBoundItem as OrderDto;
            if (selectedOrder == null)
            {
                return;
            }

            await LoadOrderDetailsAsync(selectedOrder.OrderId);
        }

        private async Task LoadOrderDetailsAsync(int orderId)
        {
            int requestVersion = ++_detailRequestVersion;
            try
            {
                lblSelectedOrderInfo.ForeColor = Color.FromArgb(71, 85, 105);
                lblSelectedOrderInfo.Text = "Đang tải chi tiết hóa đơn...";

                HttpResponseMessage response = await ApiClientService.Client.GetAsync("orders/" + orderId);
                if (IsDisposed || requestVersion != _detailRequestVersion)
                {
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    string err = await ApiClientService.ReadErrorMessageAsync(response, "Không tải được chi tiết hóa đơn!");
                    ClearOrderDetails(err);
                    lblSelectedOrderInfo.ForeColor = Color.FromArgb(185, 28, 28);
                    return;
                }

                OrderWithDetailsDto order = await response.Content.ReadFromJsonAsync<OrderWithDetailsDto>();
                if (IsDisposed || requestVersion != _detailRequestVersion)
                {
                    return;
                }

                if (order == null)
                {
                    ClearOrderDetails("Không có dữ liệu chi tiết hóa đơn.");
                    return;
                }

                string customerText = string.IsNullOrWhiteSpace(order.CustomerPhone)
                    ? order.CustomerName
                    : string.Format("{0} ({1})", order.CustomerName, order.CustomerPhone);

                lblSelectedOrderInfo.ForeColor = Color.FromArgb(30, 64, 175);
                lblSelectedOrderInfo.Text = string.Format(
                    "Mã: {0}  |  Ngày: {1:dd/MM/yyyy HH:mm}  |  KH: {2}  |  Thu ngân: {3}  |  TT: {4}  |  Tổng: {5:N0} đ  |  Giảm: {6:N0} đ  |  Thành tiền: {7:N0} đ",
                    order.OrderCode,
                    order.OrderDate,
                    customerText,
                    order.CashierName,
                    order.PaymentMethod,
                    order.TotalAmount,
                    order.DiscountAmount,
                    order.FinalAmount
                );

                dgvOrderDetails.DataSource = order.OrderDetails ?? new List<OrderDetailDto>();
            }
            catch (Exception ex)
            {
                if (!IsDisposed && requestVersion == _detailRequestVersion)
                {
                    ClearOrderDetails("Lỗi kết nối khi tải chi tiết hóa đơn: " + ex.Message);
                    lblSelectedOrderInfo.ForeColor = Color.FromArgb(185, 28, 28);
                }
            }
        }

        private void ClearOrderDetails(string message)
        {
            dgvOrderDetails.DataSource = new List<OrderDetailDto>();
            lblSelectedOrderInfo.ForeColor = Color.FromArgb(71, 85, 105);
            lblSelectedOrderInfo.Text = message;
        }
    }
}
