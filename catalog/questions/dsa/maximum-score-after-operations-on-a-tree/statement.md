There is a tree with `n` nodes numbered from `0` to `n - 1`, rooted at node `0`. Each entry `edges[i] = [a, b]` is an edge between nodes `a` and `b`, and there are `n - 1` edges in all. Node `i` has the value `values[i]`.

Begin with a score of 0. Each operation picks one node, adds that node's current value to the score, and then sets the node's value to 0. You may run as many operations as you like, on any nodes.

A tree counts as healthy when every path from the root down to a leaf adds up to a nonzero total. A leaf is a node with no children once the tree is rooted at node 0.

Return the largest score you can reach while the tree stays healthy.

## Constraints

- `2 <= n <= 2 * 10^4`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `0 <= a, b < n` for each edge `[a, b]`
- `values.length == n`
- `1 <= values[i] <= 10^9`
- The edges form a valid tree.
