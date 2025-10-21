using WebApplication2.Contexts.Discounts.Application.Dtos;
namespace WebApplication2.Contexts.Discounts.Application.Services;

public interface IDiscountService
{
    DiscountCheckResponse CalculateDiscount(DiscountCheckRequest request);
}