A shop holds balls of several colours. There are `inventory[i]` balls of colour `i`. A customer orders `orders` balls in total, of any colours, and they are sold one at a time.

A ball's price is the number of balls of its colour in stock just before it is sold, counting that ball. So a colour with 6 balls sells its first ball for 6 and its next for 5.

<figure data-figure="question"></figure>

You choose which colour to sell from at each sale. Return the largest possible total price of the `orders` balls, modulo `10^9 + 7`.

## Constraints

- `1 <= inventory.length <= 10^5`
- `1 <= inventory[i] <= 10^9`
- `1 <= orders <= min(sum of inventory, 10^9)`
