
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    [Table("Products")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Mã vạch không được để trống!")]
        [StringLength(50)]
        public string Barcode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên sản phẩm không được để trống!")]
        [StringLength(150)]
        public string ProductName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 999999999)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        [Required]
        public int CategoryId { get; set; }

        // Một sản phẩm thuộc một danh mục
        [ForeignKey(nameof(CategoryId))]
        [JsonIgnore]
        public virtual Category? Category { get; set; }

        // Một sản phẩm có thể xuất hiện trong nhiều chi tiết hóa đơn
        [JsonIgnore]
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
            = new List<OrderDetail>();

        // Kiểm tra sản phẩm sắp hết hàng
        [NotMapped]
        public bool IsLowStock => StockQuantity <= 20;
    }
}
