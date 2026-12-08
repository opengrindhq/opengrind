You are given two undirected trees. The first has `n` nodes, numbered from 0 to n - 1, and the second has `m` nodes, numbered from 0 to m - 1. Each tree is given as a list of edges, where each edge is a pair of node numbers. `edges1` describes the first tree and `edges2` describes the second.

Add exactly one new edge that joins a node of the first tree to a node of the second tree. You may choose which two nodes to join. The result is one larger tree.

Return the smallest diameter that this combined tree can have. The diameter is the number of edges on the longest path between any two of its nodes.

## Constraints

- `1 <= n, m <= 10^5`
- `edges1.length == n - 1` and `edges2.length == m - 1`
- Each edge is a pair of node numbers, inside the range of its own tree.
- Both edge lists describe valid trees. A tree with one node has an empty edge list.
