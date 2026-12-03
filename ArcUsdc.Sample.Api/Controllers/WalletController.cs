using ArcUsdc.Sample.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace ArcUsdc.Sample.Api.Controllers;

[ApiController]
[Route("api/wallet")]
public sealed class WalletController(ArcUsdcClient client) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<WalletResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<WalletResponse>> GetWallet()
    {
        var balance = await client.GetBalanceAsync();

        return Ok(new WalletResponse(client.Address, client.Network.Name, balance));
    }
    
    [HttpGet("max-sendable")]
    [ProducesResponseType<MaxSendableResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<MaxSendableResponse>> GetMaxSendable([FromQuery] string to)
    {
        var maxAmount = await client.GetMaxSendableAmountAsync(to);

        return Ok(new MaxSendableResponse(to, maxAmount));
    }
}