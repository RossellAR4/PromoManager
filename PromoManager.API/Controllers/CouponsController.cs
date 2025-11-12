using Microsoft.AspNetCore.Mvc;
using PromoManager.Application.Requests;
using PromoManager.Application.Services;
using PromoManager.Application.DTOs;

namespace PromoManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CouponsController : ControllerBase
{
    private readonly CouponAppService _service;

    public CouponsController(CouponAppService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCouponRequest req)
    {
        try
        {
            var dto = await _service.CreateAsync(req);
            return CreatedAtAction(nameof(GetByCode), new { code = dto.Code }, dto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var list = await _service.ListAsync();
        return Ok(list);
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> GetByCode(string code)
    {
        var dto = await _service.GetByCodeAsync(code);
        if (dto is null) return NotFound();
        return Ok(dto);
    }

    [HttpPost("{code}/deactivate")]
    public async Task<IActionResult> Deactivate(string code)
    {
        var (deactivated, reason) = await _service.DeactivateAsync(code);
        if (!deactivated) return BadRequest(new { message = reason });
        return Ok();
    }

    [HttpDelete("{code}")]
    public async Task<IActionResult> Delete(string code)
    {
        var deleted = await _service.DeleteAsync(code);
        if (!deleted) return NotFound();
        return NoContent();
    }

    [HttpGet("{code}/validate")]
    public async Task<IActionResult> Validate(string code)
    {
        var (valid, reason) = await _service.ValidateAsync(code, DateTime.UtcNow);
        return Ok(new { valid, reason });
    }
}
