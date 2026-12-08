A shop holds balls of several colours. Colour `i` has `inventory[i]` balls in stock. A customer wants `orders` balls, of any colours, and buys them one at a time. The price of a ball is the number of balls of its colour still in stock just before it is sold, counting that ball. So if a colour has 6 balls, the first one sold from it is priced 6, and the next one is priced 5.

Choose the order in which balls are sold, so that the total price of the `orders` balls is as large as possible. Return that maximum total, modulo `10^9 + 7`.

## Constraints

- `1 <= inventory.length <= 10^5`
- `1 <= inventory[i] <= 10^9`
- `1 <= orders <= min(sum of inventory, 10^9)`
