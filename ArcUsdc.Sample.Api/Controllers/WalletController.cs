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
}