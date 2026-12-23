A stock's prices arrive one day at a time. For each new price, report its span.

The span is the number of days in a row, ending today, whose price is at most today's price. Today counts, so a span is at least 1. An equal price counts too.

Write a class `StockSpanner`:

- `StockSpanner()` starts with no prices.
- `next(price)` records today's price and returns its span.

The picture below shows the prices of the fourth example. The last price is 4. Counting back from it, days 6, 5, 4, 3 and 2 are all at most 4, and day 1 is higher. So its span is 5.

<figure data-figure="question"></figure>

A test's first call makes the `StockSpanner`. Each later call gives it the next day's price and checks the span it returns.

## Constraints

- `1 <= price <= 10^5`
- At most `10^4` calls are made to `next`.
