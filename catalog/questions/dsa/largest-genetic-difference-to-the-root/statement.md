There is a rooted tree with `n` nodes numbered from 0 to n - 1. Each node holds a genetic value equal to its own number. The genetic difference between two values is their bitwise XOR.

You get `parents`, where `parents[i]` is the parent of node `i`. The root has `parents[root] == -1`, and every other node has a parent with a smaller or larger number, anywhere in the range from 0 to n - 1.

You also get `queries`, where `queries[i] = [node, val]`. For query `i`, look at every node on the path from `node` up to the root. That path includes `node` itself and the root. For each node `p` on it, compute `val` XOR `p`. The answer to the query is the largest of these values.

Return an array with the answer to each query, in the same order as `queries`.

## Constraints

- `2 <= parents.length <= 10^5`
- `parents` describes a tree with exactly one root, where `parents[root] == -1`.
- `1 <= queries.length <= 3 * 10^4`
- `0 <= queries[i][0] < parents.length`
- `0 <= queries[i][1] <= 2 * 10^5`
