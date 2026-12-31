# ShopBilling
Bug 1: Subtotal Loop Error

Problem: The loop started at index 1, skipping the first cart item.

Fix: Changed the loop starting index from 1 to 0.

Bug 2: Null Coupon Exception

Problem: Calling ToUpper() on a null coupon caused a NullReferenceException.

Fix: Used string.Equals() with StringComparison.OrdinalIgnoreCase to handle null values safely and support case-insensitive comparison.

Bug 3: Coupon Minimum Subtotal Condition

Problem: The condition used subtotal > 1000, so the coupon was not applied when the subtotal was exactly 1000.

Fix: Changed the condition to subtotal >= 1000.
Bug 4: Incorrect Discount Calculation

Problem: The expression 10 / 100 performed integer division and returned zero.

Fix: Changed the calculation to subtotal * 0.10m to perform decimal multiplication.

Bug 5: Incorrect GST Calculation

Problem: GST was calculated using the original subtotal instead of the amount after discount.

Fix: Calculated the discounted amount first and then applied 18% GST.
