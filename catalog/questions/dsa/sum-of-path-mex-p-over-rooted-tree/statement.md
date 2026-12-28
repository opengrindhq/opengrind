You are given a rooted tree with `n` nodes, numbered from 0 to `n - 1`. `parent[i]` is the parent of node `i`, and the root's parent is `-1`. Node `i` holds the positive integer `values[i]`.

The path from `u` to `v` is the one simple route between them. It includes both ends, and it may go up the tree, down it, or both. The MEX-P of a path is the smallest prime that divides none of the values on it.

For each node `u`, add up the MEX-P of the paths from `u` to every node `v`, including the path from `u` to itself. Return a list where entry `i` is the sum for node `i`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`, and `parent` and `values` both have length `n`
- Exactly one `parent[i]` is `-1`. Every other `parent[i]` is between 0 and `n - 1`, and the parents form one tree with no cycles
- A parent can have a larger number than its child, and the root can be any node
- `1 <= values[i] <= 10`
