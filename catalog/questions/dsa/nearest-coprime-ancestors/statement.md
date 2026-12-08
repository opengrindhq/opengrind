A tree has `n` nodes numbered from 0 to `n - 1`, joined by `n - 1` undirected edges. Node 0 is the root. Node `i` holds the value `nums[i]`.

Two values `x` and `y` are coprime when their greatest common divisor is 1.

An ancestor of a node is any node on the path from that node up to the root. The node itself does not count, and the root has no ancestors. The nearest ancestor is the one closest to the node along that path.

Return an array `answer` of size `n`. `answer[i]` is the nearest ancestor of node `i` whose value is coprime with `nums[i]`, or -1 if no ancestor qualifies.

## Constraints

- `nums.length` equals `n`, and `1 <= n <= 10^5`
- `1 <= nums[i] <= 50`
- `edges.length` is `n - 1`, and each edge is `[u, v]` with `0 <= u, v < n` and `u != v`
- The edges form a tree
