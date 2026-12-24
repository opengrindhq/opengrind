You are given the root of a perfect binary tree: every leaf is at the same depth, and every other node has two children. Each node has four fields: `val`, `left`, `right` and `next`.

Set every node's `next` to the node directly to its right on the same depth. The rightmost node on each depth has nothing to its right, so its `next` stays `null`. Every `next` starts out as `null`.

<figure data-figure="question"></figure>

Return the root of the same tree. If the tree is empty, return `null`.

Values may be negative, and several nodes may hold the same value.

The expected output lists each depth's values, read by following `next` from that depth's first node.

## Constraints

- `0 <= number of nodes <= 2^12 - 1`
- `-1000 <= Node.val <= 1000`
