You have `m` houses to place in `n` colonies. Each house goes into exactly one colony, and no colony may stay empty.

Inside a colony, every pair of houses is joined by its own landline. So a colony of `h` houses needs `h * (h - 1) / 2` landlines. Houses in different colonies are not joined.

<figure data-figure="question"></figure>

Different placements can need different totals. Return a list of two integers: the fewest landlines any placement can need in total, then the most.

The totals can be too large for a 32-bit integer.

## Constraints

- `1 <= n <= m <= 10^5`
