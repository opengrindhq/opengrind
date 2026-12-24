There are `n` boys, numbered 1 to `n`, and `m` girls, numbered 1 to `m`.

You are given a list `edges` of allowed pairs. Each entry `[a, b]` means boy `a` can be paired with girl `b`. Only listed pairs may be formed, and nobody can be in more than one pair. Some people may be in no listed pair at all.

Return the largest number of pairs that can be formed at the same time.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100`
- `1 <= m <= 100`
- `1 <= edges.length <= 100`
- `1 <= edges[i][0] <= n`
- `1 <= edges[i][1] <= m`
- Each listed pair appears once, in no particular order.
