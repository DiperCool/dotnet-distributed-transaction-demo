using MassTransit;
using Shared;

namespace ServiceB.Consumers;

public abstract class ServiceBConsumer(ILogger<ServiceBConsumer> logger) : IConsumer<ServiceBRequest>
{
    public async Task Consume(ConsumeContext<ServiceBRequest> context)
    {
        var request = context.Message;
        logger.LogInformation("Service B consumer started processing transaction: {TransactionId}", request.TransactionId);

        // Simulate asynchronous processing
        await Task.Delay(150);

        logger.LogInformation("Service B consumer finished processing transaction: {TransactionId}", request.TransactionId);

        await context.RespondAsync(new ServiceBResponse(
            TransactionId: request.TransactionId,
            Success: true,
            ServiceName: "ServiceB"
        ));
    }
}
