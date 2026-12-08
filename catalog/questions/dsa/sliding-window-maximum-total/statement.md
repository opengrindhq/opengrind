There are `days` days, numbered 1 to `days`. Restaurants stand in a line, numbered 1 to `days + window - 1`. Restaurant `j` costs `costs[j - 1]` coins.

On day `i`, you visit any one restaurant from number `i` to number `i + window - 1`. The same restaurant may be chosen on more than one day.

Return the largest total number of coins you can spend over all the days.

## Constraints

- `1 <= days <= 100000`
- `1 <= window <= 100000`
- `len(costs)` is `days + window - 1`
- `0 <= costs[j] <= 10^9`
