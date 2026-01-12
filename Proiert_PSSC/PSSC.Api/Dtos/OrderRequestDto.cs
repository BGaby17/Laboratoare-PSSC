namespace PSSC.Api.Dtos;

public class OrderRequestDto
{
    public string FirstName { get; init; } = string.Empty; 
    
    public string LastName { get; init; } = string.Empty; 
    public string Address { get; init; } = string.Empty;
    public List<OrderRequestLineDto> Lines { get; init; } = new();
}

public record OrderRequestLineDto
{
    public string ProductCode { get; init; } = string.Empty;
    public int Quantity { get; init; }
}