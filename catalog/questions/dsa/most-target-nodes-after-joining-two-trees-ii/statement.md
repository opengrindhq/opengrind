You are given two trees. The first has `n` nodes, numbered `0` to `n - 1`. The second has `m` nodes, numbered `0` to `m - 1`. The lists `edges1` and `edges2` hold their edges. Each edge `[a, b]` joins nodes `a` and `b` of that tree.

Node `u` is a **target** of node `v` when the path between them has an even number of edges. Zero is even, so every node is a target of itself.

For each node `i` of the first tree, add one edge that joins `i` to a node of the second tree. You choose that node. Then count the targets of `i` in both trees together. The added edge is removed before the next `i`, so each `i` starts from the two original trees.

Return an array `answer` of length `n`, where `answer[i]` is the largest count you can get for node `i`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n, m <= 10^5`
- `edges1.length == n - 1` and `edges2.length == m - 1`
- `edges1[i].length == edges2[i].length == 2`
- `0 <= edges1[i][j] < n` and `0 <= edges2[i][j] < m`
- `edges1` and `edges2` each form a valid tree.
