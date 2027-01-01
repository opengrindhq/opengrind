A rooted tree has `n` nodes, numbered from 0 to n - 1. `parent[i]` is the parent of node `i`. The root has no parent, so its value is -1.

You are also given pairs of nodes. For pair `k`, let `x = xs[k]` and `y = ys[k]`. Say whether `x` is an ancestor of `y`, which means that `x` lies on the path from the root down to `y`. A node counts as its own ancestor.

<figure data-figure="question"></figure>

Return one boolean per pair, in the order the pairs are given.

## Constraints

- `1 <= len(parent) <= 100000`
- Exactly one value of `parent` is -1. Every other value is a valid node number.
- The parent links form one tree with no cycles.
- `1 <= len(xs) == len(ys) <= 100000`
- `0 <= xs[k] < len(parent)` and `0 <= ys[k] < len(parent)`
