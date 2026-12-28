A tree has `n` nodes numbered from 0 to `n - 1`, joined by `n - 1` edges. Each edge has length 1. Node 0 is the root.

You start at node 0. Visit the nodes listed in `battles`, in that order, walking along edges and always taking the shortest way. Return the total distance walked.

An edge counts every time you cross it. A node may appear on the list more than once, and visiting the node you are already on adds 0.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`
- `edges` has `n - 1` rows. Each row `[u, v]` joins nodes `u` and `v`, with `0 <= u, v < n`. The rows come in any order, and so do the two nodes in a row.
- The edges form a tree.
- `1 <= battles.length <= 10^5`
- `0 <= battles[i] < n`
- The answer can be larger than a 32-bit integer can hold.
