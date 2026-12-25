There are `n` stones, numbered from 0. Stone `i` weighs `weights[i]` and has the color `colors[i]`, a number from 1 to `m`. Weights can repeat, and a color can have no stone at all.

A knapsack can hold a total weight of `capacity`. You must pick exactly one stone of each color from 1 to `m`, so `m` stones in all. The total weight of the picked stones must not be more than `capacity`.

<figure data-figure="question"></figure>

For each valid pick, the unused room is `capacity` minus the total weight of the picked stones. Return the smallest unused room over all valid picks. If no valid pick exists, return -1.

## Constraints

- `1 <= m <= n <= 100`, where `n` is the number of stones
- `len(colors) == len(weights) == n`
- `1 <= capacity <= 10^4`
- `1 <= weights[i] <= 100`
- `1 <= colors[i] <= m`
