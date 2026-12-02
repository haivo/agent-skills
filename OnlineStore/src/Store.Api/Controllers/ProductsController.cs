using Microsoft.AspNetCore.Mvc;
using Store.Api.Dtos;
using Store.Api.Entities;
using Store.Api.Features;
using Store.Api.Features.Products.Commands;
using Store.Api.Features.Products.Queries;
using Store.Api.Services;

namespace Store.Api.Controllers
{
    [ApiController]
    [Route("api/products")]
    //HVo 11/29/26
    //Remove IProductService
    //public class ProductsController(IProductService service) : ControllerBase
    public class ProductsController() : ControllerBase
    {
        //[HttpGet]
        //public ActionResult<List<Product>> GetAll() => Ok(service.GetAll());

        //[HttpGet("{id:int}")]
        //public ActionResult<Product> GetById(int id)
        //{
        //    var product = service.GetById(id);
        //    return product is null ? NotFound() : Ok(product);
        //}

        //[HttpPost]
        //public ActionResult<Product> Create (Product product)
        //{
        //    var created = service.Create(product);
        //    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        //}

        //[HttpGet]
        //public async Task<ActionResult<List<Product>>> GetAll(CancellationToken ct) =>
        //    Ok(await service.GetAllAsync(ct));

        //[HttpGet("{id:long}")]
        //public async Task<ActionResult<Product>> GetById(long id, CancellationToken ct)
        //{
        //    var product = await service.GetByIdAsync(id, ct);
        //    return product is null ? NotFound() : Ok(product);
        //}

        //HVo 11/29/26
        //[HttpGet]
        //public async Task<ActionResult<List<ProductResponse>>> GetAll(CancellationToken ct) =>
        //    Ok(await service.GetAllAsync(ct));

        //[HttpGet("{id:long}")]
        //public async Task<ActionResult<ProductResponse>> GetById(long id, CancellationToken ct)
        //{
        //    var product = await service.GetByIdAsync(id, ct);
        //    return product is null ? NotFound() : Ok(product);
        //}

        //[HttpPost]
        //public async Task<ActionResult<ProductResponse>> Create(ProductRequest request, CancellationToken ct)
        //{
        //    var created = await service.CreateAsync(request, ct);
        //    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        //}

        //HVo 12/2/26
        //User Handler per action
        [HttpGet]
        public async Task<ActionResult<List<ProductResponse>>> GetAll(
            [FromServices] IQueryHandlers<GetProducts, List<ProductResponse>> handler,
            CancellationToken ct,
            int page = 1,
            int pageSize = 20)
        {
            var products = await handler.Handle(new GetProducts(page, pageSize), ct);
            return Ok(products);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<ProductResponse>> GetById(long id,
            [FromServices] IQueryHandlers<GetProductById, ProductResponse?> handler,
            CancellationToken ct)
        {
            var product = await handler.Handle(new GetProductById(id), ct);
            return product is null ? NotFound() : Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<ProductResponse>> Create(ProductRequest request,
            [FromServices] ICommandHandlers<CreateProduct, ProductResponse> handler,
            CancellationToken ct)
        {
            var created = await handler.Handle(new CreateProduct(request), ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:long}")]
        public async Task<ActionResult<bool>> Update(long Id,
            ProductRequest request,
            [FromServices] ICommandHandlers<UpdateProduct, bool> handler,
            CancellationToken ct)
        { 
            var update = await handler.Handle(new UpdateProduct(request.Id, request), ct);
            return update ? NoContent() : NotFound();
        }

        [HttpDelete("{id:long}")]
        public async Task<ActionResult<bool>> Delete(long Id,
            [FromServices] ICommandHandlers<DeleteProduct, bool> handler,
            CancellationToken ct)
        {
            var delete = await handler.Handle(new DeleteProduct(Id), ct);
            return delete ? NoContent() : NotFound();
        }
    }
}
