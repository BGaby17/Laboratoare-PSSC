using Microsoft.EntityFrameworkCore;
using Orders.Data.Models;
using Orders.Domain.Repositories;
using Orders.Domain.Models; 
using static Orders.Domain.Models.Order;

namespace Orders.Data.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly OrdersContext _dbContext;

    public OrderRepository(OrdersContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Aceasta este metoda pe care Rider îți cere să o implementezi
    public async Task SaveOrderAsync(PlacedOrder order)
    {
        // 1. Mapăm Header-ul
        var orderDto = new OrderHeaderDto
        {
            OrderCode = order.OrderId,
            CustomerFirstName = order.Order.FirstName,
            CustomerLastName = order.Order.LastName,
            CustomerAddress = order.Order.Address.ToString(),
            TotalPrice = order.Order.TotalPrice,
            PlacedDate = order.PlacedDate,
            Lines = new List<OrderLineDto>()
        };

        // 2. Mapăm Liniile
        var productCodes = order.Order.Lines.Select(l => l.Line.Product.Value).ToList();
        var productsInDb = await _dbContext.Products
            .Where(p => productCodes.Contains(p.Code))
            .ToDictionaryAsync(p => p.Code, p => p.ProductId);

        foreach (var line in order.Order.Lines)
        {
            if (productsInDb.TryGetValue(line.Line.Product.Value, out int productId))
            {
                orderDto.Lines.Add(new OrderLineDto
                {
                    ProductId = productId,
                    Quantity = line.Line.Quantity.Value,
                    PriceAtOrderTime = line.Price
                });
            }
        }

        // 3. Salvăm
        _dbContext.Orders.Add(orderDto);
        await _dbContext.SaveChangesAsync();
    }
}