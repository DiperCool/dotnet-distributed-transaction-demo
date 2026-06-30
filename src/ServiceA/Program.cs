using MassTransit;
using Shared.Protos;
using ServiceA.Consumers;
using Microsoft.AspNetCore.Mvc;
using Shared;

var builder = WebApplication.CreateBuilder(args);

// Load Configurations (fall back to defaults for local run)
var rabbitHost = builder.Configuration.GetValue<string>("RabbitMQ:Host") ?? "localhost";
var rabbitUser = builder.Configuration.GetValue<string>("RabbitMQ:Username") ?? "guest";
var rabbitPassword = builder.Configuration.GetValue<string>("RabbitMQ:Password") ?? "guest";
var serviceCAddress = builder.Configuration.GetValue<string>("Grpc:ServiceCAddress") ?? "http://localhost:5005";

// Configure gRPC Client for Service C
builder.Services.AddGrpcClient<ServiceCGrpc.ServiceCGrpcClient>(o =>
{
    o.Address = new Uri(serviceCAddress);
});

// Configure MassTransit
builder.Services.AddMassTransit(x =>
{
    // Register Service A consumer
    x.AddConsumer<ServiceAConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitHost, "/", h =>
        {
            h.Username(rabbitUser);
            h.Password(rabbitPassword);
        });

        // Configure consumer endpoints (e.g. queue bindings)
        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

// REST Endpoint to initiate the transaction
app.MapPost("/api/transaction", async (
    [FromServices] IRequestClient<ServiceARequest> clientA,
    [FromServices] IRequestClient<ServiceBRequest> clientB,
    [FromServices] ServiceCGrpc.ServiceCGrpcClient clientC,
    ILogger<Program> logger) =>
{
    var transactionId = Guid.NewGuid().ToString();
    logger.LogInformation("Received request to start transaction: {TransactionId}", transactionId);

    try
    {
        // 1. Asynchronously call Service A and Service B via RabbitMQ (using Task.WhenAll for concurrency)
        logger.LogInformation("Sending async requests via RabbitMQ to Service A and Service B...");
        
        var requestTaskA = clientA.GetResponse<ServiceAResponse>(new ServiceARequest(transactionId));
        var requestTaskB = clientB.GetResponse<ServiceBResponse>(new ServiceBRequest(transactionId));

        await Task.WhenAll(requestTaskA, requestTaskB);

        var responseA = (await requestTaskA).Message;
        var responseB = (await requestTaskB).Message;

        logger.LogInformation("Received responses from Service A (Success={ASuccess}) and Service B (Success={BSuccess})", 
            responseA.Success, responseB.Success);

        // 2. Synchronously call Service C via gRPC
        logger.LogInformation("Synchronously calling Service C via gRPC...");
        var grpcRequest = new TransactionStepRequest
        {
            TransactionId = transactionId,
            ServiceAStatus = responseA.Success,
            ServiceBStatus = responseB.Success
        };

        var grpcResponse = await clientC.ProcessTransactionStepAsync(grpcRequest);
        logger.LogInformation("Received response from Service C (Success={CSuccess}): {Message}", 
            grpcResponse.Success, grpcResponse.Message);

        return Results.Ok(new
        {
            TransactionId = transactionId,
            Step1_RabbitMQ_ServiceA = responseA,
            Step1_RabbitMQ_ServiceB = responseB,
            Step2_gRPC_ServiceC = new
            {
                grpcResponse.Success,
                grpcResponse.Message
            },
            FinalStatus = grpcResponse.Success ? "COMPLETED" : "FAILED"
        });
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error executing transaction: {TransactionId}", transactionId);
        return Results.Problem(
            detail: ex.Message,
            statusCode: 500,
            title: "Transaction Execution Failed"
        );
    }
});

app.MapGet("/", () => "Service A is running. Use POST /api/transaction to initiate the transaction.");

app.Run();
