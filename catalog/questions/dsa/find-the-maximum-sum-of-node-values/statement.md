There is a tree of `n` nodes numbered `0` to `n - 1`. It has `n - 1` edges, and each edge `[u, v]` joins nodes `u` and `v` and can be used in either direction. Node `i` holds the value `nums[i]`.

You are also given a positive integer `k`. One move picks any edge `[u, v]` and XORs the values of both of its endpoints with `k`: `nums[u]` becomes `nums[u] ^ k`, and `nums[v]` becomes `nums[v] ^ k`. You may make any number of moves, including none.

Return the largest sum of node values you can reach.

## Constraints

- `2 <= n == nums.length <= 2 * 10^4`
- `1 <= k <= 10^9`
- `0 <= nums[i] <= 10^9`
- `edges.length == n - 1`
- `edges[i] = [u, v]` with `0 <= u, v <= n - 1`
- The edges form a tree: every node can reach every other node.
