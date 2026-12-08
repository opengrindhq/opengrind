You get `counts`, the number of fruit in each of N buckets, and an integer `target`. Pick an integer marker `x`. From a bucket holding `c` fruit you can take `c - x` when `c` is more than `x`, and nothing otherwise. The total you can take is these amounts added over all buckets.

Return the largest marker `x` whose total is at least `target`.

## Constraints

- `1 <= counts.length <= 10^5`
- `0 <= counts[i] <= 10^9`
- `1 <= target`, and `target` is less than the sum of `counts`
