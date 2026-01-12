using Microsoft.EntityFrameworkCore;
using Orders.Data;                 
using Orders.Data.Repositories;    
using Orders.Domain.Repositories;  
using Orders.Domain.Workflows;     

var builder = WebApplication.CreateBuilder(args);

// --- 1. Configurare Servicii ---

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); 

// ADĂUGAREA CORS (Corect)
builder.Services.AddCors(options => 
{
    options.AddPolicy("AllowAll", policy => 
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<OrdersContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddTransient<PlaceOrderWorkflow>(); 

var app = builder.Build();

// --- 2. Configurare Pipeline ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ⚠️ AICI ERA LIPSA: Trebuie să activezi CORS înainte de Authorization
app.UseCors("AllowAll"); 

app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrdersContext>();
    db.Database.EnsureCreated();
}

app.Run();