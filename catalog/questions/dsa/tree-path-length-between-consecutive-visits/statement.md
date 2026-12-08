A tree has `n` nodes numbered from 0 to `n - 1`, joined by `n - 1` edges. Each edge has length 1. Node 0 is the root.

You start at node 0. Visit the nodes listed in `battles`, in that order, walking along edges. Return the total distance walked. An edge counts once every time you cross it, so crossing the same edge twice adds 2. A node may be visited again, and visiting the node you are already on adds 0.

## Constraints

- `2 <= n <= 10^5`
- `edges` has `n - 1` rows, each `[u, v]` with `0 <= u, v < n`, and together they form a tree
- `1 <= battles.length <= 10^5`
- `0 <= battles[i] < n`
- The answer can be larger than a 32-bit integer can hold.
