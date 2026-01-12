namespace Orders.Domain.Models;

// 1. Linie nevalidată (date brute)
public record UnvalidatedOrderLine(string ProductCode, int Quantity);

// 2. Linie validată (obiecte corecte)
public record ValidatedOrderLine(ProductCode Product, Quantity Quantity);

// 3. Linie calculată (are preț)
public record CalculatedOrderLine(ValidatedOrderLine Line, decimal Price);
    
