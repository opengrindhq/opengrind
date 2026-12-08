There are `n` socks, numbered from 0 to `n - 1`. Sock `i` has color `colors[i]` right now.

Each pair `[a, b]` in `pairs` says that sock `a` and sock `b` must end up the same color. A sock can be repainted to any color, and repainting sock `i` costs `costs[i]`. A sock that keeps its color costs nothing.

Return the least total repainting cost that makes every pair match.

## Constraints

- `2 <= colors.length <= 10^5`
- `costs.length` equals `colors.length`
- `1 <= pairs.length <= 10^5`
- Each pair is `[a, b]` with `0 <= a, b < colors.length` and `a != b`
- `0 <= colors[i] <= 10^9`
- `0 <= costs[i] <= 10^4`
