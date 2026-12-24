You are given the root of a binary tree. The tree can have any shape: a node may have two children, one child on either side, or none. Each node has four fields: `val`, `left`, `right` and `next`.

Set every node's `next` to the next node to its right on the same depth, even when the two have different parents. The rightmost node on each depth has nothing to its right, so its `next` stays `null`. Every `next` starts out as `null`.

<figure data-figure="question"></figure>

Return the root of the same tree. If the tree is empty, return `null`.

Use only constant extra space. A recursive solution is fine: its call stack does not count as extra space.

Several nodes may hold the same value.

The expected output lists each depth's values, read by following `next` from that depth's first node.

## Constraints

- `0 <= number of nodes <= 6000`
- `-100 <= Node.val <= 100`
