A menu lists food items. Item `i` has the code `codes[i]`, the name `names[i]` and the price `prices[i]`. Every code on the menu is different.

A customer orders by listing codes in `order`. A code can appear more than once, and each time it adds that item's price to the cart. Every code in `order` appears on the menu.

Add up the prices of the ordered items to get the cart total. If the cart total is less than 300, add a surcharge of 50. Return the final amount payable. Names are not needed for the total.

## Constraints

- `1 <= codes.length <= 10^5`
- `names` and `prices` have the same length as `codes`.
- `0 <= order.length <= 10^5`
- `0 <= prices[i] <= 10^4`
- Every code in `order` is one of the codes on the menu.
- The cart total fits in a 32-bit signed integer.
