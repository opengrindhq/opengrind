You are given a list of integers `prices`, where `prices[i]` is the price of a stock on day `i`.

A period is one or more days in a row. Each day after the first must be priced exactly 1 below the day before it. A single day is always a period.

<figure data-figure="question"></figure>

Return the number of periods in `prices`. Periods that start or end on different days count separately, even when their prices are the same.

The count can be larger than a 32-bit integer can hold.

## Constraints

- `1 <= prices.length <= 10^5`
- `1 <= prices[i] <= 10^5`
