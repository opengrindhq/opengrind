You have a binary tree with `n` nodes. Each node holds a different value from `1` to `n`. The tree is given level by level, with `null` for each missing child.

You also get a list of `m` queries. A query `q` removes the node that holds `q` and every node below it. Each query starts from the full tree again.

For each query, return the height of the tree that remains. The height is the number of edges on the longest path from the root down to a remaining node. A root on its own has height `0`.

Return the answers in the same order as the queries.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`
- Node values are unique, and each is between `1` and `n`.
- `1 <= m <= min(n, 10^4)`, where `m` is the number of queries.
- `1 <= queries[i] <= n`, and no query is the root's value.
