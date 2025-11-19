using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
[Authorize] // <-- İŞTE BU KİLİT!
public class TestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Bunu görüyorsan Token'ın sağlam demektir! 😎");
    }
}