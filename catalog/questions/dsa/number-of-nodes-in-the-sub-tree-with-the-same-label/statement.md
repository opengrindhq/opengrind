You are given a tree with `n` nodes, numbered from 0 to `n - 1`. Node 0 is the root. `edges[i] = [a, b]` joins nodes `a` and `b`, and either end may be the one nearer the root.

Each node carries one lowercase letter: node `i` has the letter `labels[i]`. Letters may repeat.

The subtree of a node is that node together with every node below it. For each node, count the nodes in its subtree that carry the same letter as the node. The node itself counts.

Return a list of `n` counts, where entry `i` is the count for node `i`.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `edges.length == n - 1`
- `0 <= a, b < n` for each edge `[a, b]`, and `a != b`
- The edges form a tree: exactly one path joins any two nodes
- `labels.length == n`
- `labels` contains only lowercase English letters
