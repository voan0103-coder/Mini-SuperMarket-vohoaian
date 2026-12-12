using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Hóa đơn bán lẻ tại quầy POS
    [Table("Orders")]
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Mã hóa đơn không được để trống!")]
        [StringLength(30)]
        public string OrderCode { get; set; } = string.Empty;

        // Cho phép NULL để hỗ trợ khách mua lẻ vãng lai không đăng ký thành viên
        public int? CustomerId { get; set; }

        // Nhân viên thu ngân / quản trị lập hóa đơn (Bắt buộc)
        [Required]
        public int UserId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [StringLength(30)]
        public string PaymentMethod { get; set; } = "Tiền mặt";

        [StringLength(30)]
        public string Status { get; set; } = "Completed";

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer? Customer { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }

        // Quan hệ 1 - N: Một hóa đơn gồm nhiều dòng chi tiết sản phẩm
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
