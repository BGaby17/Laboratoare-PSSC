using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orders.Data.Models;

[Table("Product")]
public class ProductDto
{
    [Key]
    public int ProductId { get; set; }

    public string Code { get; set; } = string.Empty; // ex: P1234
        
    public string Name { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public int Stock { get; set; }
}