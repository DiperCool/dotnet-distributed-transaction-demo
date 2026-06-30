namespace Shared;

public record ServiceARequest(string TransactionId);
public record ServiceAResponse(string TransactionId, bool Success, string ServiceName);

public record ServiceBRequest(string TransactionId);
public record ServiceBResponse(string TransactionId, bool Success, string ServiceName);
