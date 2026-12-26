Each point is a pair `[day, price]`. The points come in no particular order, but no two share a day.

Sort the points by day, then join each point to the next one with a straight segment, called a step.

<figure data-figure="question"></figure>

Neighbouring steps that lie on the same straight line are drawn as one line. A line never skips over a step, so two steps with a bend between them always need two lines. A single point needs no line at all.

Return the fewest straight lines that draw every step.

## Constraints

- `1 <= stock_prices.length <= 10^5`
- Each `stock_prices[i]` has exactly two integers: `day` and `price`.
- `1 <= day, price <= 10^9`
- All days are distinct.
