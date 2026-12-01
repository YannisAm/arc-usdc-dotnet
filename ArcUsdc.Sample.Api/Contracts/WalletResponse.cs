namespace ArcUsdc.Sample.Api.Contracts;

public sealed record WalletResponse(string Address, string Network, decimal Balance);