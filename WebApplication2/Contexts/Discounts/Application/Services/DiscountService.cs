using WebApplication2.Contexts.Discounts.Application.Dtos;
namespace WebApplication2.Contexts.Discounts.Application.Services;

public class DiscountService : IDiscountService
{
    public DiscountCheckResponse CalculateDiscount(DiscountCheckRequest request)
    {
        double discountPercentage = 0.0;
        
        if (request.isFirstPurchase)
        {
            discountPercentage = 0.25;
        }
        else if (request.shoeSeason?.ToLower() == "past")
        {
            discountPercentage = 0.20;
        }
        else if (request.membershipStatus?.ToLower() == "premium")
        {
            discountPercentage = 0.15;
        }
        else if (request.shoeBrand?.ToLower() == "nike" || request.shoeBrand?.ToLower() == "adidas")
        {
            discountPercentage = 0.10;
        }

        decimal discountedPrice = request.originalPrice * (1 - (decimal)discountPercentage);

        return new DiscountCheckResponse
        {
            originalPrice = request.originalPrice,
            finalPrice = discountedPrice,
            appliedDiscountPercentage = discountPercentage * 100
        };
    }
}