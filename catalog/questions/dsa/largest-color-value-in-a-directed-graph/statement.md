A directed graph has `n` nodes, numbered from 0 to n - 1. Node `i` has the color `colors[i]`, a lowercase letter. Each entry `[a, b]` of `edges` is an arrow from node `a` to node `b`.

A path follows arrows one after another: nodes x1, x2, ..., xk where each arrow leads from one node to the next. A single node is a path too. The color value of a path is the largest number of its nodes that share a single color.

Return the largest color value over all paths in the graph. If the arrows form a loop anywhere, return -1 instead.

## Constraints

- `1 <= colors.length <= 10^5`
- `0 <= edges.length <= 10^5`
- Each `edges[j]` is `[a, b]` with `0 <= a, b < colors.length`
- The same arrow may be listed more than once, and an arrow may join a node to itself
- `colors` contains only lowercase English letters
