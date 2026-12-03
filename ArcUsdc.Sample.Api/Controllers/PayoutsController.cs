using ArcUsdc.Sample.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace ArcUsdc.Sample.Api.Controllers;

[ApiController]
[Route("api/payouts")]
public sealed class PayoutsController(ArcUsdcClient client) : ControllerBase
{
    [HttpGet("estimate")]
    [ProducesResponseType<PayoutEstimateResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<PayoutEstimateResponse>> Estimate(
        [FromQuery] string to,
        [FromQuery] decimal amount)
    {
        var maxFee = await client.EstimateTransferFeeAsync(to, amount);

        return Ok(new PayoutEstimateResponse(to, amount, maxFee, amount + maxFee));
    }
    
    [HttpPost]
    [ProducesResponseType<PayoutResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<PayoutResponse>> Create([FromBody] CreatePayoutRequest request)
    {
        var transactionHash = await client.TransferAsync(request.To, request.Amount);

        return Ok(new PayoutResponse(transactionHash, request.To, request.Amount, client.Network.Name));
    }
}