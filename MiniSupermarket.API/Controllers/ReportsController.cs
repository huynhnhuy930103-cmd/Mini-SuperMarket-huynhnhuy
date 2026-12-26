/*
- Ho ten sinh vien: Huynh Nhu Y
- Ma sinh vien: 2124110207
- Ngay tao: 15/09/2026
- Mo ta: Controller ADO.NET thuc thi Stored Procedure xuat bao cao ca ban
 */

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;
        private readonly IConfiguration _configuration;

        // Gop chung ca SupermarketDbContext va IConfiguration vao 1 Constructor
        public ReportsController(SupermarketDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // =========================================================================
        // 1. GET: /api/reports/quick?date=2026-12-15 (Code cu - EF Core)
        // =========================================================================
        [HttpGet("quick")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date = null)
        {
            DateTime targetDate = (date ?? DateTime.Today).Date;
            DateTime nextDate = targetDate.AddDays(1);

            var ordersOnDate = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.User)
                .Where(o => o.OrderDate >= targetDate && o.OrderDate < nextDate)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            int totalOrders = ordersOnDate.Count;
            decimal totalRevenue = ordersOnDate.Sum(o => o.FinalAmount);

            var bestSeller = await _context.OrderDetails
                .AsNoTracking()
                .Include(od => od.Order)
                .Include(od => od.Product)
                .Where(od => od.Order != null && od.Order.OrderDate >= targetDate && od.Order.OrderDate < nextDate)
                .GroupBy(od => new { od.ProductId, ProductName = od.Product != null ? od.Product.ProductName : "Không xác định" })
                .Select(g => new
                {
                    g.Key.ProductName,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalSales = g.Sum(x => x.SubTotal)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .ThenByDescending(x => x.TotalSales)
                .FirstOrDefaultAsync();

            var orderSummaries = ordersOnDate.Select(o => new
            {
                o.OrderCode,
                o.OrderDate,
                CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                Cashier = o.User != null ? o.User.Username : string.Empty,
                o.TotalItems,
                o.FinalAmount,
                o.PaymentMethod
            }).ToList();

            return Ok(new
            {
                Date = targetDate.ToString("yyyy-MM-dd"),
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                BestSeller = bestSeller != null
                    ? $"{bestSeller.ProductName} ({bestSeller.TotalQuantity} sp)"
                    : "Chưa có dữ liệu",
                Orders = orderSummaries
            });
        }

        // =========================================================================
        // 2. GET: api/reports/revenue-by-cashier (Tiet 3 - Stored Procedure)
        // =========================================================================
        [HttpGet("revenue-by-cashier")]
        public IActionResult GetRevenueByCashier()
        {
            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetRevenueByCashier", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var item = new CashierRevenueDto
                                {
                                    CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                    TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                                    TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                                        ? Convert.ToDecimal(reader["TotalRevenue"])
                                        : 0m,
                                    TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                                        ? Convert.ToInt32(reader["TotalPointsAwarded"])
                                        : 0
                                };

                                reportList.Add(item);
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                        });
                    }
                }
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // =========================================================================
        // 3. BÀI TẬP 3.1: GET: api/reports/revenue-by-date-range
        // =========================================================================
        [HttpGet("revenue-by-date-range")]
        public IActionResult GetRevenueByDateRange([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
        {
            if (fromDate > toDate)
            {
                return BadRequest(new { message = "Ngày bắt đầu (fromDate) không được lớn hơn ngày kết thúc (toDate)!" });
            }

            var reportList = new List<object>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetRevenueByDateRange", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate.Date;
                    command.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate.Date.AddDays(1).AddTicks(-1);

                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                reportList.Add(new
                                {
                                    cashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                                    totalOrders = Convert.ToInt32(reader["TotalOrders"]),
                                    totalRevenue = reader["TotalRevenue"] != DBNull.Value
                                        ? Convert.ToDecimal(reader["TotalRevenue"])
                                        : 0m
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new { success = false, message = "Lỗi SQL: " + ex.Message });
                    }
                }
            }

            return Ok(new
            {
                success = true,
                fromDate = fromDate.ToString("yyyy-MM-dd"),
                toDate = toDate.ToString("yyyy-MM-dd"),
                data = reportList
            });
        }

        // =========================================================================
        // BÀI TẬP 3.2: TOP 5 SẢN PHẨM BÁN CHẠY NHẤT (Phục vụ Dashboard Admin)
        // GET: api/reports/top5-products
        // =========================================================================
        [HttpGet("top5-products")]
        public IActionResult GetTop5SellingProducts()
        {
            var topProducts = new List<object>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetTop5SellingProducts", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                topProducts.Add(new
                                {
                                    productId = Convert.ToInt32(reader["ProductId"]),
                                    barcode = reader["Barcode"] == DBNull.Value ? string.Empty : reader["Barcode"].ToString()!,
                                    productName = reader["ProductName"] == DBNull.Value ? string.Empty : reader["ProductName"].ToString()!,
                                    totalQuantitySold = reader["TotalQuantitySold"] != DBNull.Value
                                        ? Convert.ToInt32(reader["TotalQuantitySold"])
                                        : 0,
                                    totalRevenue = reader["TotalRevenue"] != DBNull.Value
                                        ? Convert.ToDecimal(reader["TotalRevenue"])
                                        : 0m
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new { success = false, message = "Lỗi SQL: " + ex.Message });
                    }
                }
            }

            return Ok(new
            {
                success = true,
                total = topProducts.Count,
                data = topProducts
            });
        }
    }
}