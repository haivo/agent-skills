using Microsoft.EntityFrameworkCore;
using Store.Api.Data;
using Store.Api.Dtos;
using Store.Api.Features;
using Store.Api.Features.Products.Commands;
using Store.Api.Features.Products.Queries;
using Store.Api.Features.Orders.Commands;
using Store.Api.Features.Orders.Queries;
using Store.Api.Middleware;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
//HVo 12/1/26
builder.Services.AddScoped<IQueryHandlers<GetProductById, ProductResponse?>, GetProductByIdHandler>();
builder.Services.AddScoped<IQueryHandlers<GetProducts, List<ProductResponse>>, GetProductsHandler>();

builder.Services.AddScoped<ICommandHandlers<CreateProduct, ProductResponse>, CreateProductHandler>();
builder.Services.AddScoped<ICommandHandlers<UpdateProduct, bool>, UpdateProductHandler>();
builder.Services.AddScoped<ICommandHandlers<DeleteProduct, bool>, DeleteProductHandler>();
builder.Services.AddScoped<ICommandHandlers<CreateOrder, OrderResponse>, CreateOrderHandler>();
builder.Services.AddScoped<IQueryHandlers<GetOrderById, OrderResponse?>, GetOrderByIdHandler>();

builder.Services.AddDbContext<StoreDbContext>(option => 
    option.UseSqlServer(builder.Configuration.GetConnectionString("OnlineStore")));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Add by HVo 12/2/26
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();
// Add by HVo 12/2/26
app.UseExceptionHandler();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Local testing uses plain HTTP; HTTPS is still enforced everywhere else.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
