You have `n` identical candies and three children. Hand out every candy. Each child gets a whole number of candies, possibly zero, and at most `limit`.

Return the number of ways to do this. Two ways differ when at least one child gets a different number of candies. So 1, 2 and 0 is a different way from 2, 1 and 0. If there is no way, return 0.

The answer can be too large for a 32-bit integer.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^6`
- `1 <= limit <= 10^6`
