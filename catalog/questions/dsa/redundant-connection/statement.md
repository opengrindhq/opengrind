A tree is a connected graph with no loops. Here the graph starts as a tree on the nodes `1` to `n`, and then one extra edge is added between two nodes that were not already joined. The graph is given as `edges`: a list of `n` pairs `[a, b]`, one per edge, in input order. Each pair has `a < b`, and no pair repeats.

Return the pair to remove so that the rest of the graph is a tree on all `n` nodes. If several pairs would work, return the one that comes last in `edges`.

## Constraints

- `3 <= n <= 1000`, where `n` is the number of nodes and also `edges.length`
- `1 <= a < b <= n` for every pair `[a, b]`
- The graph is connected, and no pair repeats.
