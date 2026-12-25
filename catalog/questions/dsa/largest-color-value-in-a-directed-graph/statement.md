A directed graph has `n` nodes, numbered from 0 to `n - 1`. Node `i` has the color `colors[i]`, a lowercase letter. Each entry `[a, b]` of `edges` is an arrow from node `a` to node `b`.

A path starts at any node and follows arrows from one node to the next. A single node is a path too. The value of a path is the largest number of its nodes that share one color.

<figure data-figure="question"></figure>

Return the largest value over all paths in the graph. If the graph has a loop anywhere, return -1 instead. A loop is a path along the arrows that comes back to a node it has already passed.

## Constraints

- `1 <= colors.length <= 10^5`
- `0 <= edges.length <= 10^5`
- Each `edges[j]` is `[a, b]` with `0 <= a, b < colors.length`
- The same arrow may be listed more than once
- An arrow may lead from a node back to itself, which is a loop
- `colors` contains only lowercase English letters
