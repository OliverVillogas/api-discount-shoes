namespace WebApplication2.Contexts.Discounts.Application.Dtos;

public class DiscountCheckRequest
{
    public decimal originalPrice { get; set; }
    public string membershipStatus { get; set; }
    public string shoeBrand { get; set; }
    public string shoeSeason { get; set; }
    public bool isFirstPurchase { get; set; }
}