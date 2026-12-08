Picture a perfect binary tree with `2^n - 1` nodes, labelled 1 to `2^n - 1` level by level. Node 1 is the root. Every node that has children has two of them: node `v` has `2 * v` on the left and `2 * v + 1` on the right.

You get a list of queries. Each query is a pair `[a, b]` of two different labels. For each query, add an extra edge between nodes `a` and `b`. The extra edge closes exactly one cycle with the tree path between `a` and `b`. Find how many edges that cycle has. If `a` and `b` are already joined by a tree edge, the cycle has two edges.

Each query starts from the plain tree: remove the extra edge before the next query.

Return one answer per query, in the same order.

## Constraints

- `2 <= n <= 30`
- `1 <= queries.length <= 10^5`
- `queries[i]` holds two different labels, each from 1 to `2^n - 1`
