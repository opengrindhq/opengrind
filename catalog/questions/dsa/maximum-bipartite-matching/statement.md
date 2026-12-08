There are `n` boys and `m` girls. Boys are numbered 1 to `n` and girls are numbered 1 to `m`.

You are given a list `edges` of potential pairs. Each entry `[a, b]` means boy `a` can be paired with girl `b`. Only listed pairs may be formed, and nobody can be in more than one pair.

Return the largest number of pairs that can be formed.

## Constraints

- `1 <= n <= 100`
- `1 <= m <= 100`
- `1 <= edges.length <= 100`
- `1 <= edges[i][0] <= n`
- `1 <= edges[i][1] <= m`
- Each listed pair appears once.
