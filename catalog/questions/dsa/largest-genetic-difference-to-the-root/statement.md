A rooted tree has `n` nodes, numbered from 0 to `n - 1`. A node's genetic value is its own number. The genetic difference between two values is their bitwise XOR.

You get `parents`, where `parents[i]` is the parent of node `i`. The root is the one node with `parents[i] == -1`. It can be any node, and a parent's number can be smaller or larger than its child's.

You also get `queries`, where `queries[i] = [node, val]`. For each query, look at every node `p` on the path from `node` up to the root, with `node` and the root both included. Find the largest value of `val XOR p`. The number `val` doesn't have to be a node of the tree.

<figure data-figure="question"></figure>

Return a list with the answer to each query, in the order of `queries`.

## Constraints

- `2 <= parents.length <= 10^5`
- `parents` describes a tree with exactly one root.
- `1 <= queries.length <= 3 * 10^4`
- `0 <= queries[i][0] < parents.length`
- `0 <= queries[i][1] <= 2 * 10^5`
