A tree has `n` nodes numbered from 0 to `n - 1`, joined by `n - 1` undirected edges. Node 0 is the root. Node `i` holds the value `nums[i]`, and values may repeat.

Two values are coprime when their greatest common divisor is 1. So 1 is coprime with every value, including 1.

The ancestors of a node are the nodes above it, on the path from its parent up to the root. The node itself does not count, and the root has no ancestors. The nearest ancestor is the one closest to the node on that path.

Return an array `answer` of size `n`. `answer[i]` is the number of the nearest ancestor of node `i` whose value is coprime with `nums[i]`, or -1 if there is none.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `nums.length` equals `n`, and `1 <= n <= 10^5`
- `1 <= nums[i] <= 50`
- `edges.length` is `n - 1`, and each edge is `[u, v]` with `0 <= u, v < n` and `u != v`. Either end may be the parent.
- The edges form a tree
