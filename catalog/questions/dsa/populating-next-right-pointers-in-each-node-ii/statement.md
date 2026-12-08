You are given a binary tree whose nodes have four fields: `val`, `left`, `right` and `next`. The tree can have any shape. A node may have one child, two children, or none.

Set every node's `next` to the node directly to its right on the same depth. The rightmost node on each depth keeps `next` as `null`. Every `next` starts out as `null`.

Return the root.

Use only constant extra space. A recursive solution is fine: its call stack does not count as extra space.

## Constraints

- `0 <= number of nodes <= 6000`
- `-100 <= Node.val <= 100`
- Extra space is O(1), apart from the call stack of a recursive solution.
