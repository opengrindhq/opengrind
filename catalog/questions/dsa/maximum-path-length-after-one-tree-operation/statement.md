You are given two trees. Each tree is a list of edges, and an edge `[a, b]` joins nodes `a` and `b`. The first tree's nodes are numbered 0 up to the number of its edges, and the same holds for the second tree. A tree with no edges is a single node.

You may make at most one change:

- delete one edge from either tree, or
- add one new edge that joins a node of the first tree to a node of the second tree.

After the change, or with no change at all, find the longest simple path in the resulting graph. A simple path never visits a node twice. Return the number of edges on that path.

## Constraints

- `0 <= len(first_edges) <= 10^5`
- `0 <= len(second_edges) <= 10^5`
- Each tree is connected and has no cycles.
