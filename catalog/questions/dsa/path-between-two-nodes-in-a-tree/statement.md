You are given a tree of `n` nodes, numbered 0 to `n - 1`, as an array `parent`: `parent[i]` is the parent of node `i`, and exactly one node, the root, has `-1` in that slot. Each node reaches the root through parent links, and no node loops back on itself.

Given two node numbers `n1` and `n2`, list the nodes along the one route that connects them, starting at `n1` and ending at `n2`, with both endpoints included. Since only one such route exists between any two nodes, the list is fixed. When `n1` and `n2` coincide, the list holds that single node.

## Constraints

- `1 <= parent.length <= 10^5`
- `parent[i]` is `-1` for exactly one node, the root; every other value is a node label from 0 to `n - 1`
- The parent links form a tree: no cycles, and every node reaches the root
- `0 <= n1, n2 < parent.length`
