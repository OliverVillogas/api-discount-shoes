namespace WebApplication2.Contexts.Discounts.Application.Dtos;

public class DiscountCheckResponse
{
    public decimal originalPrice { get; set; }
    public decimal finalPrice { get; set; }
    public double appliedDiscountPercentage { get; set; }
}