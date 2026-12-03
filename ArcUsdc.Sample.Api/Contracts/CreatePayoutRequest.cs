namespace ArcUsdc.Sample.Api.Contracts;

public sealed record CreatePayoutRequest(string To, decimal Amount);