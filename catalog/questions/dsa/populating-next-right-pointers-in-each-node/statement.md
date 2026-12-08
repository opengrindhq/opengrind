You are given a perfect binary tree. Every leaf is at the same depth, and every node that is not a leaf has exactly two children. Each node has four fields: `val`, `left`, `right` and `next`.

Set every node's `next` to the node directly to its right on the same depth. The rightmost node on each depth keeps `next` as `null`. Every `next` starts out as `null`.

Return the root.

## Constraints

- `0 <= number of nodes <= 2^12 - 1`
- `-1000 <= Node.val <= 1000`
