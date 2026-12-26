/*
 * Ho ten sinh vien: Huynh Nhu Y
 * Ma sinh vien: 2124110207
 * Ngay tao: 26/12/2026
 * Mo ta: Cac lop DTO phuc vu nghiep vu thanh toan gio hang POS (Tiet 5)
 */
namespace MiniSupermarket.API.Models
{
    // DTO bieu dien tung dong san pham trong gio hang
    public class CartItemCheckoutDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    // DTO nhan yeu cau thanh toan tong the tu may POS
    public class PosCheckoutRequestDto
    {
        // Tai khoan thu ngan dang dung ca truc
        public string CashierUsername { get; set; } = string.Empty;

        // Ma dinh danh khach hang (neu khach vang lai co the truyen 0 hoac ID khach vang lai)
        public int CustomerId { get; set; }

        // Hinh thuc thanh toan (mac dinh: Tien mat)
        public string PaymentMethod { get; set; } = "Tiền mặt";

        // Giam gia (neu co)
        public decimal DiscountAmount { get; set; } = 0m;

        // Danh sach cac mon hang can thanh toan
        public List<CartItemCheckoutDto> Items { get; set; } = new();
    }
}
