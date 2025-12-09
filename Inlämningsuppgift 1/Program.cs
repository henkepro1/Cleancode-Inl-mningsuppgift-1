using Inlämningsuppgift_1.Infrastructure.Middleware;
using Inlämningsuppgift_1.Infrastructure.Repository;
using Inlämningsuppgift_1.Interfaces.IRepository;
using Inlämningsuppgift_1.Interfaces.IServices;
using Inlämningsuppgift_1.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITokenRepository, TokenRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

app.UseRouting();
app.UseAuthMiddleware();
app.UseEndpoints(endpoints => {  endpoints.MapControllers(); });

app.Run();

