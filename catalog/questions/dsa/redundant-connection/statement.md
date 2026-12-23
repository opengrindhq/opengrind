A tree is a graph where every node is linked to every other and there is no loop. You are given a graph that was a tree on the nodes `1` to `n`, until one extra edge was added between two nodes that had no edge between them.

`edges` lists the graph's `n` edges. Each is a pair `[a, b]` that links nodes `a` and `b`, both ways.

Return the edge to remove so that the rest is a tree on all `n` nodes. If several edges would work, return the one that comes last in `edges`.

<figure data-figure="question"></figure>

## Constraints

- `3 <= n <= 1000`, where `n` is the number of nodes and also `edges.length`
- `1 <= a < b <= n` for every pair `[a, b]`
- Every node is linked to every other, and no pair repeats.
