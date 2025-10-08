using MassTransit;
using Microsoft.EntityFrameworkCore;
using Ordering.Application.EventHandler;
using Ordering.Application.Services;
using Ordering.Infrastructure.Consumer;
using Ordering.Infrastructure.Data;
using Ordering.Infrastructure.Messaging;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) =>
{
    cfg.ReadFrom.Configuration(ctx.Configuration);
});
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<OrderCreatedEventHandler>();
}); 
builder.Services.AddDbContext<OrderDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddMassTransit(x =>
{
    //register consumers if any
    x.AddConsumer<OrderEventConsumer>();
    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitMqSettings = builder.Configuration.GetSection("RabbitMq");
        cfg.Host(rabbitMqSettings["Host"], "/", h =>
        {
            h.Username(rabbitMqSettings["Username"]!);
            h.Password(rabbitMqSettings["Password"]!);
        });
        //configure endpoints for consumers
        //creates and binds queues automatically
        cfg.ReceiveEndpoint("OrderEvent", e =>
        {
            e.ConfigureConsumer<OrderEventConsumer>(context);

        });

    });
});
builder.Services.AddScoped<OrderService>(); 
builder.Services.AddHostedService<OutboxProcessor>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
