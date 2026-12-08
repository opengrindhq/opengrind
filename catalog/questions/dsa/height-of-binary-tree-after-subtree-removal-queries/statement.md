You have a binary tree with `n` nodes. Each node holds a unique value from `1` to `n`. The tree is given level by level, with `null` for each missing child.

For each query value `q`, remove the whole subtree whose root holds `q`. That removes the node and every node below it. Each query starts from the full tree again, so the queries do not affect one another.

For each query, return the height of the tree that remains. The height is the largest number of edges on a path from the root down to any node that remains. The root itself is never removed.

Return one answer per query, in the same order as the queries.

## Constraints

- `2 <= n <= 10^5`
- Node values are unique and each is between `1` and `n`.
- `1 <= m <= min(n, 10^4)`, where `m` is the number of queries.
- `1 <= queries[i] <= n`, and no query is the root's value.
