There are `n` socks, numbered from 0 to `n - 1`. Sock `i` has color `colors[i]`. Colors are numbers, and two socks match when their colors are equal.

Each pair `[a, b]` in `pairs` says that socks `a` and `b` must end up the same color. You can repaint sock `i` to any color for `costs[i]`. A sock that keeps its color costs nothing.

Return the least total cost that makes every pair match.

A sock may be in several pairs, or in none. The same pair may be listed more than once.

<figure data-figure="question"></figure>

## Constraints

- `2 <= colors.length <= 10^5`
- `costs.length` equals `colors.length`
- `1 <= pairs.length <= 10^5`
- Each pair is `[a, b]` with `0 <= a, b < colors.length` and `a != b`
- `0 <= colors[i] <= 10^9`
- `0 <= costs[i] <= 10^4`
