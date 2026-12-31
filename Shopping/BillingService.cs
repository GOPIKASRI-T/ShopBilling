namespace ShopBilling.Core;

public class BillingService
{
    public decimal GetSubtotal(List<CartItem> items)
    {
        decimal subtotal = 0;

        for (int i = 0; i < items.Count; i++)
        {
            subtotal += items[i].Price * items[i].Quantity;
        }

        return subtotal;
    }

    public decimal GetDiscount(decimal subtotal, string? coupon)
    {
        if (string.Equals(coupon, "SAVE10", StringComparison.OrdinalIgnoreCase) && subtotal >= 1000)
        {
            return subtotal * 0.10m;
        }

        return 0;
    }

    public decimal GetTotal(decimal subtotal, decimal discount)
    {
        decimal discountedAmount = subtotal - discount;
        decimal gst = discountedAmount * 0.18m;

        return discountedAmount + gst;
    }
}