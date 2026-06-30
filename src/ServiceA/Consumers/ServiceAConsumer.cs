using MassTransit;
using Shared;

namespace ServiceA.Consumers;

public abstract class ServiceAConsumer(ILogger<ServiceAConsumer> logger) : IConsumer<ServiceARequest>
{
    public async Task Consume(ConsumeContext<ServiceARequest> context)
    {
        var request = context.Message;
        logger.LogInformation("Service A consumer started processing transaction: {TransactionId}", request.TransactionId);
        
        // Simulate asynchronous processing
        await Task.Delay(100);

        logger.LogInformation("Service A consumer finished processing transaction: {TransactionId}", request.TransactionId);

        await context.RespondAsync(new ServiceAResponse(
            TransactionId: request.TransactionId,
            Success: true,
            ServiceName: "ServiceA"
        ));
    }
}
