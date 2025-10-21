using Microsoft.AspNetCore.Mvc;
using WebApplication2.Contexts.Discounts.Application.Dtos;
using WebApplication2.Contexts.Discounts.Application.Services;

namespace WebApplication2.Contexts.Discounts.Presentation.Controllers;

[ApiController]
[Route("api/discount")]
public class DiscountController : ControllerBase
{
    private readonly IDiscountService _discountService;

    // Constructor donde se recibe el servicio (Inyección de Dependencias)
    public DiscountController(IDiscountService discountService)
    {
        _discountService = discountService;
    }
    
    [HttpPost("check")]
    public IActionResult CheckDiscount([FromBody] DiscountCheckRequest request)
    {
        // Llama al servicio para hacer el trabajo y devuelve la respuesta
        var response = _discountService.CalculateDiscount(request);
        return Ok(response);
    }
}