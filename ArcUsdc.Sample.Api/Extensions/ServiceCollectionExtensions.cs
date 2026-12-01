using ArcUsdc.Sample.Api.Configuration;

namespace ArcUsdc.Sample.Api.Extensions;

public static class ServiceCollectionExtensions
{
    // this IServiceCollection makes the class as an extension method to builder.Services
    public static IServiceCollection AddArcUsdcClient(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(ArcUsdcSettings.SectionName)
            .Get<ArcUsdcSettings>() ?? new ArcUsdcSettings();

        if (string.IsNullOrWhiteSpace(settings.PrivateKey))
        {
            throw new InvalidOperationException(
                "ArcUsdc:PrivateKey is not configured. " +
                "Set it with: dotnet user-secrets set \"ArcUsdc:PrivateKey\" \"<your key>\"");
        }

        var options = new ArcUsdcClientOptions
        {
            Network = GetNetwork(settings.Network),
            RpcUrl = settings.RpcUrl,
            RequireChecksum = settings.RequireChecksum
        };

        services.AddSingleton(new ArcUsdcClient(settings.PrivateKey, options));

        return services;
    }

    private static ArcNetwork GetNetwork(string networkName)
    {
        if (string.Equals(networkName, "Testnet", StringComparison.OrdinalIgnoreCase))
        {
            return ArcNetwork.Testnet;
        }

        if (string.Equals(networkName, "Mainnet", StringComparison.OrdinalIgnoreCase))
        {
            return ArcNetwork.Mainnet;
        }

        throw new InvalidOperationException(
            $"Unknown ArcUsdc:Network '{networkName}'. Use 'Testnet' or 'Mainnet'.");
    }
}