# arc-usdc-dotnet

![CI](https://github.com/YannisAm/arc-usdc-dotnet/actions/workflows/ci.yml/badge.svg)

A .NET library for sending and receiving USDC on [Arc](https://www.arc.io), Circle's stablecoin-native blockchain.

> ⚠️ **Early development.** Tested on Arc Testnet. Mainnet support is experimental. Not ready for real funds.

## Why

Arc has official SDKs for Node.js and Python, but nothing for .NET.
This library aims to let .NET developers accept and send USDC payments
without dealing with the underlying blockchain details.

## Quickstart (5 minutes)

**You need:** the [.NET 10 SDK](https://dotnet.microsoft.com/download) and `git`.

**1. Get the code and run the sample**

```bash
git clone https://github.com/YannisAm/arc-usdc-dotnet.git
cd arc-usdc-dotnet
dotnet run --project ArcUsdc.Sample
```

The sample creates a test wallet (`wallet.key`) and prints its address.

**2. Get free test USDC**

Open the [Circle Faucet](https://faucet.circle.com), choose **Arc Testnet**, and paste your address.

**3. Run it again**

```bash
dotnet run --project ArcUsdc.Sample
```

You'll see your balance and the network fee. Type `y` to send 0.01 test USDC.
Paste the transaction hash into the [Arc Testnet explorer](https://explorer.testnet.arc.io) to see it on-chain.

**4. Use it in your own project**

Until the NuGet package is published, reference the project directly.
Continuing from step 3 (you are inside `arc-usdc-dotnet`):

```bash
cd ..
dotnet new console -n MyArcApp
cd MyArcApp
dotnet add reference ../arc-usdc-dotnet/ArcUsdc/ArcUsdc.csproj

cat > Program.cs << 'EOF'
using ArcUsdc;

var client = new ArcUsdcClient(ArcUsdcClient.GenerateKey());
Console.WriteLine($"Address: {client.Address}");
Console.WriteLine($"Balance: {await client.GetBalanceAsync()} USDC");
EOF

dotnet run
```

This creates a new wallet each time, so the balance will be 0. That's expected:
you're now calling Arc from your own code.

On Windows, use Git Bash or WSL, or replace the contents of `Program.cs` manually.

## ASP.NET Core API sample

A minimal REST API showing how to use the library in a web application:
dependency injection, configuration from `appsettings.json`, the private key
in User Secrets, and library exceptions mapped to `ProblemDetails` responses.

> ⚠️ **Demo only.** The API has no authentication: anyone who can reach it can
> send funds from its wallet. Run it locally only.

**Run it**

```bash
cd ArcUsdc.Sample.Api
dotnet user-secrets set "ArcUsdc:PrivateKey" "<your test private key>"
dotnet run
```

Then use `ArcUsdc.Sample.Api.http` (Rider / Visual Studio / VS Code REST Client) to call the endpoints.

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/wallet` | Address, network and balance |
| `GET` | `/api/wallet/max-sendable?to=...` | Maximum amount that can be sent |
| `GET` | `/api/payouts/estimate?to=...&amount=...` | Maximum network fee for a payout |
| `POST` | `/api/payouts` | Send USDC: `{ "to": "0x...", "amount": 1.5 }` |

| Error | HTTP status |
|---|---|
| Invalid address or amount | `400 Bad Request` |
| Insufficient balance, failed or rejected transfer | `422 Unprocessable Content` |
| Arc network unavailable | `502 Bad Gateway` |

## Current features

- Get the USDC balance of a wallet
- Send USDC to another address
- Input validation (address format, checksum, zero address, amount precision)
- Network fee estimation before sending
- Protection against sending more than balance + network fee
- Detection of transactions that were mined but failed
- Typed exceptions (`InsufficientBalanceException`, `TransactionFailedException`, `ArcNetworkException`)
- Configurable options (network, custom RPC URL, strict checksum mode)
- Get the maximum sendable amount (balance minus maximum network fee)
- Unit tests with CI on every pull request

## Quick example

```csharp
var key = ArcUsdcClient.GenerateKey();
var client = new ArcUsdcClient(key);

Console.WriteLine($"Address: {client.Address}");

decimal balance = await client.GetBalanceAsync();
Console.WriteLine($"Balance: {balance} USDC");

decimal fee = await client.EstimateTransferFeeAsync("0xRecipientAddress", 1.5m);
Console.WriteLine($"Estimated network fee: {fee} USDC");

string txHash = await client.TransferAsync("0xRecipientAddress", 1.5m);
Console.WriteLine($"Transaction: {txHash}");
```
Fee estimates return the maximum network fee. The actual fee charged is usually lower.

## Configuration

By default the client uses **Arc Testnet**. You can change this with `ArcUsdcClientOptions`:

```csharp
var client = new ArcUsdcClient(key, new ArcUsdcClientOptions
{
    Network = ArcNetwork.Testnet,                  // which Arc network to use
    RpcUrl = "https://your-own-rpc-provider.com",  // optional: your own RPC endpoint
    RequireChecksum = true                         // optional: reject addresses without a checksum
});

Console.WriteLine($"Network: {client.Network.Name}");
```

| Option | Default | Description |
|---|---|---|
| `Network` | `ArcNetwork.Testnet` | The Arc network to connect to |
| `RpcUrl` | the network's public RPC | Use your own RPC provider instead |
| `RequireChecksum` | `false` | Only accept checksummed (mixed-case) addresses |

## Error handling

Every failure has its own exception type, so you can react to each case:

```csharp
try
{
    await client.TransferAsync("0xRecipientAddress", 10m);
}
catch (InsufficientBalanceException ex)
{
    Console.WriteLine($"Not enough USDC. Missing: {ex.Missing} USDC");
}
catch (TransactionFailedException ex)
{
    Console.WriteLine($"Transaction {ex.TransactionHash} was mined but failed.");
}
catch (ArcNetworkException ex)
{
    Console.WriteLine($"Network problem: {ex.Message}");
}
```

Invalid input (bad address, zero or negative amount, more than 6 decimals)
throws `ArgumentException` before anything is sent to the network.

## Key management

This library never stores or logs private keys. It receives the key from your
application and uses it only to sign transactions. **Where you keep the key is
your application's responsibility.**

| Environment | Recommended storage |
|---|---|
| Local development | [.NET User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) or an environment variable |
| Production | A secret manager such as Azure Key Vault or AWS Secrets Manager |
| High-value production | An HSM or cloud KMS, where the key never leaves secure hardware *(planned: signer support)* |

Never commit private keys to source control. The sample stores its test key in a
plain `wallet.key` file **for demo purposes only**.

## Roadmap

### ✅ Phase 1: Core library
- [x] USDC balance and transfers
- [x] Address and amount validation (checksum, zero address, 6-decimal precision)
- [x] Network fee estimation with explicit EIP-1559 fees
- [x] Max sendable amount
- [x] Detection of failed transactions
- [x] Typed exceptions
- [x] Network configuration (testnet, experimental mainnet, custom RPC, strict checksum)
- [x] Unit tests and CI

### ✅ Phase 1.5: Getting started in 5 minutes
- [x] Quickstart guide
- [x] Sample ASP.NET Core API (balance, fee estimate, payouts)

### 🚧 Phase 2: Payments and reliability
- [ ] Incoming payment detection
- [ ] Idempotency (no duplicate payments)
- [ ] `CancellationToken` support on all async methods
- [ ] `TransferRejectedException` for blocklisted addresses
- [ ] Signer support for HSM / cloud KMS
- [ ] - [ ] Fee estimate checks balance first (`InsufficientBalanceException`)

### Phase 3: ASP.NET Core integration
- [ ] Separate `ArcUsdc.AspNetCore` package
- [ ] `services.AddArcUsdc(...)` with configuration from `appsettings.json`
- [ ] Background service for incoming payments
- [ ] Sample web API that accepts USDC payments
- [ ] `dotnet new` template for a ready-to-run payments API

### Phase 4: Release
- [ ] `src` / `tests` / `samples` folder structure
- [ ] XML documentation for all public APIs
- [ ] Multi-targeting (`netstandard2.0` + `net10.0`)
- [ ] First preview release on NuGet

## Built with

- [.NET 10](https://dotnet.microsoft.com)
- [Nethereum](https://nethereum.com)

## License

This project is licensed under the [MIT License](LICENSE).