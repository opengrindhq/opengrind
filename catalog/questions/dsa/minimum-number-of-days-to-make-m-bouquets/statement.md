Some rose bushes stand in a row. Bush `i` blooms on day `bloom_day[i]` and stays in bloom from then on. Several bushes may bloom on the same day.

A bouquet needs `k` bushes that stand next to each other, all in bloom. Each bush can go into at most one bouquet.

<figure data-figure="question"></figure>

Return the earliest day on which you can make `m` bouquets. If the row can never give `m` bouquets, return `-1`.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `bloom_day`
- `1 <= bloom_day[i] <= 10^9`
- `1 <= m <= 10^6`
- `1 <= k <= n`
