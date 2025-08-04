using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
[Authorize]
public class SecureController : ControllerBase
{
    [HttpGet("admin-only")] 
    public IActionResult AdminOnly()
    {
        return Ok("Você é um admin!");
    }

    [HttpGet("user-only")]
    public IActionResult UserOnly()
    {
        return Ok("Você é um usuário comum!");
    }

    [HttpGet("qualquer-logado")]
    public IActionResult QualquerLogado()
    {
        return Ok("Qualquer usuário autenticado pode ver isso.");
    }
}
