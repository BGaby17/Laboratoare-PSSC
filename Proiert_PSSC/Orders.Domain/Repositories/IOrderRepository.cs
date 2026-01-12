using System.Collections.Generic;
using System.Threading.Tasks;
using Orders.Domain.Models;
using static Orders.Domain.Models.Order;

namespace Orders.Domain.Repositories;

public interface IOrderRepository
{
    Task SaveOrderAsync(PlacedOrder order);
}