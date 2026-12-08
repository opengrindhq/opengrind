There is a tree with `n` nodes, numbered from 0 to `n - 1`. Node `i` holds the value `nums[i]`. The tree has `n - 1` undirected edges, listed in `edges`.

You may delete some of the edges. Deleting edges splits the tree into connected pieces. The value of a piece is the sum of the values of its nodes.

Return the largest number of edges you can delete so that every piece has the same value.

## Constraints

- `1 <= n <= 2 * 10^4`
- `nums.length` is `n`
- `1 <= nums[i] <= 50`
- `edges.length` is `n - 1`
- Each `edges[i]` is `[a, b]` with `0 <= a, b <= n - 1`
- The edges form a tree
