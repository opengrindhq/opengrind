You have `n` identical candies and three children. You must hand out every candy. Each child receives a whole number of candies, possibly zero, and no child may receive more than `limit` candies.

Count the ways to do this. Two ways are different when at least one child receives a different number of candies. For example, the first child getting 1 candy and the second getting 2 is a different way from the first getting 2 and the second getting 1.

Return the number of ways. The answer can be larger than a 32-bit integer.

## Constraints

- `1 <= n <= 10^6`
- `1 <= limit <= 10^6`
