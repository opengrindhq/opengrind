You are given a rooted tree with `n` nodes, numbered from 0 to `n - 1`. `parent[i]` is the parent of node `i`, and `value[i]` is its value. Exactly one node, the root, has parent -1. It can be any node, not only node 0.

<figure data-figure="question"></figure>

A node's subtree is the node itself and every node below it. The node's total is the XOR (bitwise exclusive or) of all the values in its subtree. A node with nothing below it has its own value as its total.

Find the total of every node, and add these totals up with ordinary addition. Return that sum modulo `10^9 + 7`.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `parent` and of `value`
- Every entry of `parent` other than the root's is a node number from 0 to `n - 1`
- The parent links form a single tree with no cycles
- `0 <= value[i] <= 10^9`
