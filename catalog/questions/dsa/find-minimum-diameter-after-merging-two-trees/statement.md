You are given two undirected trees. The first has `n` nodes, numbered from 0 to `n - 1`. The second has `m` nodes, numbered from 0 to `m - 1`. Each tree is a list of edges, `edges1` for the first and `edges2` for the second. An edge `[a, b]` joins nodes `a` and `b` of that tree.

Add exactly one new edge, from any node of the first tree to any node of the second. This makes one larger tree.

The **diameter** of a tree is the number of edges on the longest path between any two of its nodes. Return the smallest diameter the larger tree can have.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n, m <= 10^5`
- `edges1.length == n - 1` and `edges2.length == m - 1`
- Both lists describe valid trees. A tree with one node has an empty list.
