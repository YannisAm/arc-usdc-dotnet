namespace ArcUsdc.Sample.Api.Contracts;

public sealed record PayoutResponse(string TransactionHash, string To, decimal Amount, string Network);
