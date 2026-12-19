using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
            dtpReportDate.Value = DateTime.Today;
            SetupOrdersGrid();
        }

        private void SetupOrdersGrid()
        {
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.Columns.Clear();

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "OrderCode", HeaderText = "Mã hóa đơn", Width = 140 });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OrderDate",
                HeaderText = "Thời gian",
                Width = 145,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CustomerName", HeaderText = "Khách hàng", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Cashier", HeaderText = "Thu ngân", Width = 120 });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalItems",
                HeaderText = "Số SP",
                Width = 75,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FinalAmount",
                HeaderText = "Thành tiền",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PaymentMethod", HeaderText = "Thanh toán", Width = 120 });
        }

        private async void FormQuickReport_Load(object sender, EventArgs e)
        {
            await LoadReportAsync();
        }

        private async void btnRunReport_Click(object sender, EventArgs e)
        {
            await LoadReportAsync();
        }

        private async Task LoadReportAsync()
        {
            try
            {
                btnRunReport.Enabled = false;
                string dateStr = dtpReportDate.Value.ToString("yyyy-MM-dd");

                HttpResponseMessage response = await ApiClientService.Client.GetAsync("reports/quick?date=" + dateStr);
                if (!response.IsSuccessStatusCode)
                {
                    string err = await ApiClientService.ReadErrorMessageAsync(response, "Không tải được báo cáo doanh thu!");
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                QuickReportDto report = await response.Content.ReadFromJsonAsync<QuickReportDto>();
                if (report == null)
                {
                    return;
                }

                lblTotalOrders.Text = report.TotalOrders.ToString();
                lblTotalRevenue.Text = string.Format("{0:N0} đ", report.TotalRevenue);
                lblBestSeller.Text = string.IsNullOrWhiteSpace(report.BestSeller) ? "Chưa có dữ liệu" : report.BestSeller;
                dgvOrders.DataSource = report.Orders ?? new List<QuickReportOrderDto>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRunReport.Enabled = true;
            }
        }
    }
}
