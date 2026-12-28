A tree has `n` nodes, numbered from `0` to `n - 1`. Node `i` has the value `nums[i]`. Each entry `[a, b]` of `edges` is an undirected edge that joins nodes `a` and `b`.

You may delete any of the edges, or none. The tree then falls apart into connected pieces. A piece is worth the sum of the values of its nodes.

<figure data-figure="question"></figure>

Return the largest number of edges you can delete so that every piece is worth the same.

## Constraints

- `1 <= n <= 2 * 10^4`
- `nums.length` is `n`
- `1 <= nums[i] <= 50`
- `edges.length` is `n - 1`
- `0 <= a, b <= n - 1` for each edge `[a, b]`
- The edges form a tree
