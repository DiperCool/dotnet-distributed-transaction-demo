using MassTransit;
using ServiceB.Consumers;

var builder = WebApplication.CreateBuilder(args);

// Load RabbitMQ configurations (fall back to localhost for local debugging)
var rabbitHost = builder.Configuration.GetValue<string>("RabbitMQ:Host") ?? "localhost";
var rabbitUser = builder.Configuration.GetValue<string>("RabbitMQ:Username") ?? "guest";
var rabbitPassword = builder.Configuration.GetValue<string>("RabbitMQ:Password") ?? "guest";

builder.Services.AddMassTransit(x =>
{
    // Register the consumer
    x.AddConsumer<ServiceBConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitHost, "/", h =>
        {
            h.Username(rabbitUser);
            h.Password(rabbitPassword);
        });

        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

app.MapGet("/", () => "Service B is running. Listening to RabbitMQ queue for ServiceBRequest.");

app.Run();
