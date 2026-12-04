using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Store.Api.Dtos;
using Store.Api.Features;
using Store.Api.Features.Orders.Commands;
using Store.Api.Features.Orders.Queries;
using Store.Api.Middleware;

namespace Store.Api.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        [HttpGet("{id:long}")]
        public async Task<ActionResult<OrderResponse>> GetById(long id,
            [FromServices] IQueryHandlers<GetOrderById, OrderResponse?> handler,
            CancellationToken ct)
        {
            var order = await handler.Handle(new GetOrderById(id), ct);
            return order is null ? throw new NotFoundExceptions($"Order with Id {id} not found.") : Ok(order);
        }

        [HttpPost]
        public async Task<ActionResult<OrderResponse>> Create(OrderRequest request,
            [FromServices] ICommandHandlers<CreateOrder, OrderResponse> handler,
            CancellationToken ct)
        {
            var created = await handler.Handle(new CreateOrder(request), ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
    }
}
