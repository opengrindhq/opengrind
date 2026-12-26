You are given a tree of `n` nodes, numbered 0 to `n - 1`, as an array `parent`. `parent[i]` is the parent of node `i`. Exactly one node, the root, has `-1` there instead. The root can be any node.

You are also given two nodes, `n1` and `n2`. Return the list of nodes on the path from `n1` to `n2`, in order, with both ends included. A path moves between a node and its parent, in either direction, and visits no node twice. In a tree there is exactly one such path between any two nodes.

If `n1` and `n2` are the same node, the list holds that one node.

<figure data-figure="question"></figure>

## Constraints

- `1 <= parent.length <= 10^5`
- `parent[i]` is `-1` for exactly one node, the root. Every other value is a node number from 0 to `n - 1`.
- The parent links form a tree: there are no cycles, and every node reaches the root.
- `0 <= n1, n2 < parent.length`
