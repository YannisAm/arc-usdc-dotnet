namespace ArcUsdc.Sample.Api.Contracts;

public sealed record MaxSendableResponse(string To, decimal MaxAmount);