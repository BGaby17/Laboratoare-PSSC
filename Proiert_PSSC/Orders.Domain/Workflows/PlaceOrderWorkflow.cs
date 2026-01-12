using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Orders.Domain.Events;
using Orders.Domain.Models;
using Orders.Domain.Operations;
using Orders.Domain.Repositories;
using static Orders.Domain.Events.OrderPlacedEvent;
using static Orders.Domain.Models.Order;

namespace Orders.Domain.Workflows;

public class PlaceOrderWorkflow
    {
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ILogger<PlaceOrderWorkflow> _logger;

        public PlaceOrderWorkflow(IProductRepository productRepo, IOrderRepository orderRepo, ILogger<PlaceOrderWorkflow> logger)
        {
            _productRepository = productRepo;
            _orderRepository = orderRepo;
            _logger = logger;
        }

        public async Task<OrderPlacedEvent.IOrderPlacedEvent> ExecuteAsync(PlaceOrderCommand command)
        {
            // 1. Încărcăm datele necesare (IO)
            var productCodes = command.OrderLines.Select(l => l.ProductCode);
            var existingProducts = await _productRepository.GetExistingProductsAsync(productCodes);
            var prices = await _productRepository.GetProductPricesAsync(productCodes);

            // Funcții ajutătoare pentru operații
            Func<string, bool> checkExists = (code) => existingProducts.Any(p => p.Value == code);
            Func<ProductCode, decimal> getPrice = (code) => prices.FirstOrDefault(p => p.Key.Value == code.Value).Value;

            // 2. Pipeline-ul de business (Pure Logic)
            IOrder order = new UnvalidatedOrder(command.OrderLines, command.FirstName, command.LastName, command.Address);
            
            // Validate -> Calculate
            order = new ValidateOrderOperation(checkExists).Transform(order);
            order = new CalculateOrderOperation(getPrice).Transform(order);

            // 3. Persistență (Dacă totul e OK)
            if (order is Order.CalculatedOrder calculated)
            {
                // Trecem în starea Placed
                var placedOrder = new Order.PlacedOrder(calculated, DateTime.Now, Guid.NewGuid().ToString());
                
                await _orderRepository.SaveOrderAsync(placedOrder);
                order = placedOrder;
            }

            // 4. Returnăm evenimentul
            return order.ToEvent();
        }
    }