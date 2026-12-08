Houses are to be linked by landlines. You have `m` houses and `n` colonies. Each house goes into exactly one colony, and no colony may stay empty.

Inside one colony, each pair of houses gets its own landline. Houses in different colonies have no links at all. A colony holding `h` houses therefore needs `h * (h - 1) / 2` landlines.

Over all valid placements, return a list of two integers: the fewest total landlines any placement can need, followed by the most.

## Constraints

- `1 <= n <= m <= 10^5`
- The totals can be larger than a 32-bit integer.