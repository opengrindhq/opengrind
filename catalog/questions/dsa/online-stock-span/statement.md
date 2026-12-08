Build a class that records one day's price of a stock at a time. Each time a new price comes in, it reports the span of that price.

The span of today's price is the number of consecutive days, counting today and going back in time, on which the price was less than or equal to today's price.

Implement the `StockSpanner` class:

- `StockSpanner()` starts with no days recorded.
- `next(price)` records today's price and returns its span.

## Constraints

- `1 <= price <= 10^5`
- At most `10^4` calls are made to `next`.
