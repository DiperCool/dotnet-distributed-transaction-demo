using Grpc.Core;
using Shared.Protos;

namespace ServiceC.Services;

public class ServiceCGrpcService(ILogger<ServiceCGrpcService> logger) : ServiceCGrpc.ServiceCGrpcBase
{
    public override Task<TransactionStepResponse> ProcessTransactionStep(
        TransactionStepRequest request,
        ServerCallContext context)
    {
        logger.LogInformation("Processing transaction {TransactionId} on Service C. Service A status: {ServiceAStatus}, Service B status: {ServiceBStatus}",
            request.TransactionId, request.ServiceAStatus, request.ServiceBStatus);

        // Service C logic - check if both Service A and Service B were successful
        bool isSuccess = request.ServiceAStatus && request.ServiceBStatus;

        return Task.FromResult(new TransactionStepResponse
        {
            Success = isSuccess,
            Message = isSuccess 
                ? "Transaction processed successfully by Service C." 
                : "Transaction failed because upstream services reported failure."
        });
    }
}
