You are given a rooted tree with `n` nodes, numbered from 0 to `n - 1`. Node `i` has the parent `parent[i]`. The root has parent `-1`, and no other node does. Node `i` holds the positive integer `values[i]`.

A path joins two nodes `u` and `v`. It is the list of nodes on the simple route from `u` to `v`, including both ends. The MEX-P of a path is the smallest prime that divides none of the values on that path.

For each node `u`, add up the MEX-P of the path from `u` to every node `v` in the tree, including `v = u`. Return a list where entry `i` is that sum for node `i`.

## Constraints

- `1 <= n <= 10^5`, and `parent` and `values` both have length `n`
- Exactly one `parent[i]` is `-1`, the root. Every other `parent[i]` is between 0 and `n - 1`, and the parents form a tree with no cycles
- `1 <= values[i] <= 10`
