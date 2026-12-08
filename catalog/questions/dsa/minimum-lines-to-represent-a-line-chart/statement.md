Each point is a pair `[day, price]`. Days are distinct, but the points come in no particular order. Sort the points by day, then join each point to the next one with a straight segment.

Neighbouring segments that lie on the same straight line can be drawn as one line. A single point needs no line at all.

Return the fewest straight lines that cover every segment.

## Constraints

- `1 <= stock_prices.length <= 10^5`
- Each `stock_prices[i]` has exactly two values: `day` and `price`.
- `1 <= day, price <= 10^9`
- All days are distinct.
