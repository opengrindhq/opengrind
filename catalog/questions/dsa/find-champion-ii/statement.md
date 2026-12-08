The tournament has `n` teams, labelled `0` through `n - 1`. You are given `edges`, where `edges[i] = [a, b]` means team `a` is stronger than team `b`.

A team is the champion when no other team is stronger than it. Return the champion if there is exactly one team like that. Otherwise return `-1`.

The results are consistent: no two teams are each stronger than the other, and if `a` is stronger than `b` and `b` is stronger than `c`, then `a` is stronger than `c`.

## Constraints

- `1 <= n <= 100`
- `0 <= edges.length <= n * (n - 1) / 2`
- `edges[i].length == 2`
- `0 <= edges[i][j] <= n - 1`, and `edges[i][0] != edges[i][1]`
- No pair of teams appears in `edges` more than once.
