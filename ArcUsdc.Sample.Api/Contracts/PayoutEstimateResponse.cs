namespace ArcUsdc.Sample.Api.Contracts;

public sealed record PayoutEstimateResponse(
    string To,
    decimal Amount,
    decimal MaxNetworkFee,
    decimal MaxTotal);