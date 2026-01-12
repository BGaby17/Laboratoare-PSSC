using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orders.Data.Models;

[Table("OrderLine")]
public class OrderLineDto
{
    [Key]
    public int LineId { get; set; }

    // Foreign Key către Comandă
    public int OrderHeaderId { get; set; }
        
    // Navigation Property (Opțional, dar util)
    [ForeignKey("OrderHeaderId")]
    public OrderHeaderDto? OrderHeader { get; set; }

    // Foreign Key către Produs (Reținem doar ID-ul produsului)
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PriceAtOrderTime { get; set; }
}