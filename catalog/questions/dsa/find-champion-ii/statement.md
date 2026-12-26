There are `n` teams in a tournament, numbered from `0` to `n - 1`. You are given `edges`, where `edges[i] = [a, b]` means team `a` is stronger than team `b`: `a` beats `b`.

A team is unbeaten when no edge says another team is stronger than it. If exactly one team is unbeaten, it is the champion: return it. Otherwise return `-1`.

<figure data-figure="question"></figure>

Some pairs of teams may not appear in `edges`. Then neither of the two counts as stronger. The edges are consistent: if `a` is stronger than `b`, and `b` is stronger than `c`, then `a` is stronger than `c`, and that edge is listed too.

## Constraints

- `1 <= n <= 100`
- `0 <= edges.length <= n * (n - 1) / 2`
- `edges[i].length == 2`
- `0 <= edges[i][j] <= n - 1`, and `edges[i][0] != edges[i][1]`
- No pair of teams appears in `edges` more than once, in either order.
