A rooted tree has nodes numbered from 0 to n - 1. `parent[i]` is the parent of node `i`. The root has parent -1, and no other node does.

For each query `k`, you get two nodes, `xs[k]` and `ys[k]`. Return whether `xs[k]` is an ancestor of `ys[k]`. Node `x` is an ancestor of node `y` when `x` lies on the path from the root down to `y`. A node counts as its own ancestor.

Return one boolean per query, in the same order as the queries.

## Constraints

- `1 <= len(parent) <= 100000`
- Exactly one value of `parent` is -1, for the root. Every other value is a valid node number.
- The parent links form one tree with no cycles.
- `1 <= len(xs) == len(ys) <= 100000`
- `0 <= xs[k] < len(parent)` and `0 <= ys[k] < len(parent)`
