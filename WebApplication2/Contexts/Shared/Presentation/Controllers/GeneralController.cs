using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Contexts.Shared.Presentation.Controllers;

[ApiController]
[Route("api")]

public class GeneralController : ControllerBase 
{
    [HttpGet("membership/status")]
    public IActionResult GetMembershipStatus()
    {
        var statuses = new[] { "premium", "regular" };
        return Ok(statuses);
    }

    [HttpGet("shoe/brands")]
    public IActionResult GetShoeBrands()
    {
        var brands = new[] { "Nike", "Adidas", "Reebok", "Puma", "Vans" };
        return Ok(brands);
    }

    [HttpGet("shoe/seasons")]
    public IActionResult GetShoeSeasons()
    {
        var seasons = new[] { "current", "past" };
        return Ok(seasons);
    }
}