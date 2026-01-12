using Microsoft.AspNetCore.Mvc;
using Orders.Domain.Models;      // Pentru PlaceOrderCommand
using Orders.Domain.Workflows;   // Pentru Workflow
using PSSC.Api.Dtos;             // Pentru DTO-ul de mai sus
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using static Orders.Domain.Events.OrderPlacedEvent;

namespace PSSC.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly ILogger<OrdersController> _logger;
    private readonly PlaceOrderWorkflow _workflow;

    // Injectăm Workflow-ul prin constructor
    public OrdersController(ILogger<OrdersController> logger, PlaceOrderWorkflow workflow)
    {
        _logger = logger;
        _workflow = workflow;
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] OrderRequestDto request)
    {
        // 1. Mapăm datele de la API (DTO) la Domain (Command)
        var orderLines = request.Lines
            .Select(l => new UnvalidatedOrderLine(l.ProductCode, l.Quantity))
            .ToList();

        var command = new PlaceOrderCommand(orderLines, request.FirstName ,request.LastName,request.Address);

        // 2. Executăm Workflow-ul
        var result = await _workflow.ExecuteAsync(command);

        // 3. Returnăm răspunsul HTTP în funcție de rezultat
        return result switch
        {
            OrderPlacedSucceededEvent success => Ok(new { 
                OrderId = success.OrderId, 
                Total = success.TotalPrice, 
                Status = "Comanda plasată cu succes!" 
            }),
                
            OrderPlacedFailedEvent failed => BadRequest(new { 
                Error = failed.Reason 
            }),
                
            _ => StatusCode(500, "Eroare internă necunoscută")
        };
    }
}