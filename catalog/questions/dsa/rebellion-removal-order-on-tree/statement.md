There are `n` nodes numbered 0 to `n - 1`. Node 0 is the root. Every other node `i` has a parent, `parent[i]`, and following parents from any node always leads to node 0.

Each node is loyal or rebellious: `rebellious[i]` is 1 for rebellious and 0 for loyal. The root is always loyal.

Remove nodes one at a time. A node may be removed when it is not the root, it is rebellious, and none of its current children is loyal. If several nodes can be removed, remove the one with the smallest number. When a node is removed, each of its children becomes a child of its parent. Keep removing until no node can be removed.

Return the numbers of the removed nodes, in the order they were removed.

## Constraints

- `1 <= n <= 100000`
- `parent[0]` is -1; for every other node, `0 <= parent[i] < n`, and the parents form a tree that reaches node 0.
- `rebellious[i]` is 0 or 1, and `rebellious[0]` is 0.
