using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HoldMicroservice.DTOer;
using HoldMicroservice.Service;

namespace HoldMicroservice.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HoldController : ControllerBase
{
    private readonly IHoldService _holdService;

    public HoldController(IHoldService holdService)
    {
        _holdService = holdService;
    }
    
    //henter en oversigt over alle tilgængelige hold.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<HoldOversigtDto>>> GetAlleHold()
    {
        var hold = await _holdService.GetAlleHoldAsync();

        return Ok(hold);
    }
    
    //henter detaljer for et specifikt hold.
    [HttpGet("{holdId:guid}")]
    public async Task<ActionResult<HoldDetaljerDto>> GetHold(Guid holdId)
    {
        var hold = await _holdService.GetHoldByIdAsync(holdId);

        if (hold == null)
            return NotFound();

        return Ok(hold);
    }
    
    //henter den indloggede brugers bookinger.
    [Authorize]
    [HttpGet("mine-hold")]
    public async Task<ActionResult<IEnumerable<MineHoldDto>>> GetMineHold()
    {
        var medlemId = Guid.Parse(
            User.FindFirst("sub")!.Value);

        var mineHold =
            await _holdService.GetMineHoldAsync(medlemId);

        return Ok(mineHold);
    }
    
    //booker den indloggede bruger på et hold.
    //[Authorize]
    [HttpPost("book")]
    public async Task<ActionResult<BookingResponseDto>> BookHold(
        BookingRequestDto request)
    {
       /* var medlemId = Guid.Parse(
            User.FindFirst("sub")!.Value); */
       var medlemId =  Guid.NewGuid();
        var resultat =
            await _holdService.BookHoldAsync(
                medlemId,
                request.HoldId);

        return Ok(resultat);
    }
    
    //afmelder den indloggede bruger fra et hold.
    [Authorize]
    [HttpDelete("{holdId:guid}/afmeld")]
    public async Task<IActionResult> AfmeldHold(Guid holdId)
    {
        var medlemId = Guid.Parse(
            User.FindFirst("sub")!.Value);

        await _holdService.AfmeldHoldAsync(
            medlemId,
            holdId);

        return NoContent();
    }
}