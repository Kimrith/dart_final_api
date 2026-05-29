using final_dart.Data;
using final_dart.Commands.Auth;
using final_dart.Commands.Products;
using final_dart.Queries.Products;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure Entity Framework Core with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register CQRS Dependencies for Auth
builder.Services.AddScoped<RegisterCommand>();
builder.Services.AddScoped<LoginCommand>();

// Register CQRS Dependencies for Products
builder.Services.AddScoped<AddProductCommand>();
builder.Services.AddScoped<UpdateProductCommand>();
builder.Services.AddScoped<DeleteProductCommand>();
builder.Services.AddScoped<GetAllProductsQuery>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();