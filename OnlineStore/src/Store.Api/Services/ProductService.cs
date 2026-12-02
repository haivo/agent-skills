using Microsoft.EntityFrameworkCore;
using Store.Api.Data;
using Store.Api.Dtos;
using Store.Api.Entities;


namespace Store.Api.Services;

public interface IProductService
{
    //List<Product> GetAll();
    //Product? GetById(int id);
    //Product Create(Product product);

    //HVo 11/28/26
    //Task<List<Product>> GetAllAsync(CancellationToken ct);
    //Task<Product?> GetByIdAsync(long id, CancellationToken ct);
    //Task<Product> CreateAsync(Product product, CancellationToken ct);

    //HVo 11/29/26
    Task<List<ProductResponse>> GetAllAsync(CancellationToken ct);
    Task<ProductResponse?> GetByIdAsync(long id, CancellationToken ct);
    Task<ProductResponse> CreateAsync(ProductRequest request, CancellationToken ct);
}

public class ProductService(StoreDbContext db) : IProductService
{
    //private readonly List<Product> _products =
    //[
    //    new Product { Id = 1, Name = "Keyboard", Price = 49.99m },
    //    new Product { Id = 2, Name = "Mouse", Price = 19.99m }
    //];
    //public List<Product> GetAll() => _products;
    //public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

    //public Product Create(Product product)
    //{
    //    product.Id = _products.Count == 0 ? 1 : _products.Max(p => p.Id) + 1;
    //    _products.Add(product);
    //    return product;
    //}

    //HVo 11/28/26
    //public Task<List<Product>> GetAllAsync(CancellationToken ct) =>
    //    db.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync(ct);

    //public Task<Product?> GetByIdAsync(long id, CancellationToken ct) =>
    //    db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);

    //public async Task<Product> CreateAsync(Product product, CancellationToken ct)
    //{
    //    product.Id = 0;
    //    db.Products.Add(product);
    //    await db.SaveChangesAsync(ct);
    //    return product;
    //}

    //HVo 11/29/26
    public Task<List<ProductResponse>> GetAllAsync(CancellationToken ct) =>
        db.Products
          .OrderBy(p => p.Id)
          .Select(p => new ProductResponse(
              p.Id,
              p.Name,
              p.Category,
              p.Color,
              p.UnitPrice,
              p.AvailableQuantity))
          .ToListAsync(ct);
    public Task<ProductResponse?> GetByIdAsync(long id, CancellationToken ct) =>
        db.Products
          .Where(p => p.Id == id)
          .Select(p => new ProductResponse(
              p.Id,
              p.Name,
              p.Category,
              p.Color,
              p.UnitPrice,
              p.AvailableQuantity))
          .FirstOrDefaultAsync(ct);
    public async Task<ProductResponse> CreateAsync(ProductRequest request, CancellationToken ct)
    {
        var product = new Product
        {
            Name = request.Name,
            Category = request.Category,
            Color = request.Color,
            UnitPrice = request.UnitPrice,
            AvailableQuantity = request.AvailableQuantity
        };

        db.Products.Add(product);
        await db.SaveChangesAsync(ct);

        return new ProductResponse(
            product.Id,
            product.Name,
            product.Category,
            product.Color,
            product.UnitPrice,
            product.AvailableQuantity);
    }
}
