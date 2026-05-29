using Microsoft.AspNetCore.Mvc;
using EstoqueApi.DTOs;
using EstoqueApi.Services;

namespace EstoqueApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _service;

    public AuthController(AuthService service)
    {
        _service = service;
    }

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody] RegisterDto dto)
    {
        var (response, erro) = await _service.RegistrarAsync(dto);
        if (erro is not null) return BadRequest(new { erro });
        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var (response, erro) = await _service.LoginAsync(dto);
        if (erro is not null) return Unauthorized(new { erro });
        return Ok(response);
    }
}
