A tree is a set of nodes joined by links, with exactly one path between any two nodes.

You are given a tree of `n` nodes, labelled from `0` to `n - 1`. Each `edges[i] = [a, b]` is a link between nodes `a` and `b`. It works in both directions.

You may choose any node as the root. The height of the tree is then the number of links on the longest path that starts at the root.

<figure data-figure="question"></figure>

Return every root that gives the smallest possible height, in any order.

A tree with one node has no links, and its only node is the answer.

## Constraints

- `1 <= n <= 2 * 10^4`
- `edges.length == n - 1`
- `0 <= a, b < n` for every link `[a, b]`
- `a != b`
- The links form a tree, with no link repeated.
