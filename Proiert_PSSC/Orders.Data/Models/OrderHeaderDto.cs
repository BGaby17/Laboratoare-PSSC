using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orders.Data.Models;

[Table("OrderHeader")]
public class OrderHeaderDto
{
    [Key]
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty; // Un GUID unic

    public string CustomerFirstName { get; set; } = string.Empty;
    public string CustomerLastName { get; set; } = string.Empty;
    public string CustomerAddress { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }

    public DateTime PlacedDate { get; set; }

    // Relația One-to-Many cu liniile comenzii
    public ICollection<OrderLineDto> Lines { get; set; } = new List<OrderLineDto>();
}