namespace ArcUsdc.Sample.Api.Configuration;

public sealed class ArcUsdcSettings
{
    public const string SectionName = "ArcUsdc";

    public string? PrivateKey { get; set; }
    public string Network { get; set; } = "Testnet";
    public string? RpcUrl { get; set; }
    public bool RequireChecksum { get; set; }
}