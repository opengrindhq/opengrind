You are given a tree with `n` nodes, numbered from 0 to `n - 1`. It has `n - 1` edges, and exactly one path joins any two nodes. `edges[i] = [a, b]` joins nodes `a` and `b`.

Node 0 is the root. Every node carries one lowercase letter: node `i` has the letter `labels[i]`.

For each node `v`, look at the subtree rooted at `v`. That is `v` together with every node below it. Count the nodes in that subtree whose letter matches the letter of `v`. Node `v` itself counts.

Return these counts as a list, where entry `i` belongs to node `i`.

## Constraints

- `1 <= n <= 10^5`
- `edges.length == n - 1`
- `0 <= edges[i][0], edges[i][1] < n`, and the two ends of an edge differ
- `labels.length == n`
- `labels` contains only lowercase English letters
