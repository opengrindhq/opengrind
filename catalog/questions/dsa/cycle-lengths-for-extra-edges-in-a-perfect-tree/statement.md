A perfect binary tree has `2^n - 1` nodes, labelled 1 to `2^n - 1` level by level, left to right. Node 1 is the root. Every node `v` above the last level has two children: `2 * v` on the left and `2 * v + 1` on the right.

You get a list of queries. Each query is a pair `[a, b]` of two different labels. Add one extra edge between nodes `a` and `b`. Together with the tree path from `a` to `b`, it closes exactly one cycle. Find how many edges that cycle has, counting the extra edge.

<figure data-figure="question"></figure>

If a tree edge already joins `a` and `b`, the extra edge is a second edge between them, and the cycle has two edges.

Each query starts from the plain tree: the extra edge is removed before the next query.

Return one answer per query, in the same order.

## Constraints

- `2 <= n <= 30`
- `1 <= queries.length <= 10^5`
- `queries[i]` holds two different labels, each from 1 to `2^n - 1`
