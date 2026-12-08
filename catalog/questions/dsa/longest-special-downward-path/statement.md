You are given a tree with `n` nodes numbered `0` to `n - 1`, rooted at node `0`. The tree has `n - 1` edges. Each edge is `[u, v, length]`: it joins nodes `u` and `v` and has a positive length. Node `i` holds the value `nums[i]`.

A downward path goes from a node to one of its descendants, always from a parent to a child. Its length is the total length of its edges. A single node counts as a downward path of length 0 with one node.

A downward path is special when no value appears three times on it, and at most one value appears twice. Every other value on it appears once.

Return `[longest, fewest]`. `longest` is the largest length of any special downward path. `fewest` is the smallest number of nodes that a special downward path of that length can have.

## Constraints

- `2 <= n <= 5 * 10^4`
- `edges.length == n - 1`, and each edge is `[u, v, length]`
- `0 <= u, v < n`
- `1 <= length <= 10^3`
- `nums.length == n`
- `0 <= nums[i] <= 5 * 10^4`
- The edges form a tree.
