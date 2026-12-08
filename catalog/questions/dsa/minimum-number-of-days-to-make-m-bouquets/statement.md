A row of `n` rose bushes stands in a garden. Bush `i` comes into bloom on day `bloom_day[i]` and stays in bloom from then on.

A bouquet is made from `k` bushes that stand next to each other in the row, and all of them must be in bloom. Each bush can go into at most one bouquet.

Return the earliest day on which `m` bouquets can be made. If no set of `m` bouquets can ever be made, return `-1`.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `bloom_day`
- `1 <= bloom_day[i] <= 10^9`
- `1 <= m <= 10^6`
- `1 <= k <= n`
