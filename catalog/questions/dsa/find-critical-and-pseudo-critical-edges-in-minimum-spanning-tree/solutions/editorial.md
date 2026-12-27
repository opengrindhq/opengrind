## Rebuild the cheapest tree for each edge

A graph can have many cheapest spanning trees, and an edge's kind depends on all of them.

The first example has three, and the picture below shows them all. An edge in all three is critical. An edge in only some of them is pseudo-critical.

<figure data-figure="three-trees"></figure>

Listing every spanning tree would settle it. But a graph with 100 vertices and 200 edges can have far too many to list.

**We don't need every tree, only the lowest total. Change one thing about an edge, rebuild one cheapest tree, and see whether that total can still be reached.**

### Build one cheapest tree

A spanning tree of `n` vertices has `n - 1` edges. To build a cheapest one, sort the edges by weight and read them once. A group is a set of vertices that the kept edges already connect.

- **The edge joins two groups:** keep it. No lighter edge can join them.
- **Both ends are in one group:** skip it. It would only close a loop, which is a cycle.

<figure data-figure="one-tree"></figure>

This is Kruskal's algorithm. The groups are kept with union-find: each vertex points at a parent, and the last parent, the root, names the group. This first tree gives us `base`, the lowest total. Here it is 4.

### Ask two questions about each edge

1. **Can we reach `base` without it?** Rebuild with the edge left out. If the total goes up, or some vertex can't be reached, every cheapest tree uses the edge. It is critical.
2. **If so, can we reach `base` with it?** Rebuild with the edge kept before all the others. If the total is still `base`, some cheapest tree uses it. It is pseudo-critical.

The picture below asks these questions about every edge. Watch edge 2. The first tree skipped it, yet it belongs in the answer.

<figure data-figure="two-rebuilds"></figure>

A rebuild can also join every vertex but cost more. The second example shows this. Without a light edge the total goes up, so that edge is critical. With the heavy edge the total goes up too, so no cheapest tree uses it, and it goes in neither list.

<figure data-figure="heavy-edge"></figure>

### Why two rebuilds are enough

The first rebuild finds the lowest total among the trees without the edge. If that is above `base`, no tree without the edge is a cheapest tree.

The second finds the lowest total among the trees with the edge. Its two ends start in one group, and the rest are joined as cheaply as they can be. If that is above `base`, no cheapest tree has the edge.

The order matters. A critical edge also reaches `base` in the second rebuild, so ask the first question first.

### Two easy mistakes

**Testing only the edges of the first tree.** When weights tie, the first tree is just one of several choices. With three edges of weight 1 in a triangle, the first tree holds two of them, and the third is missed.

**Not counting the edges of a rebuilt tree.** Without edge 3 of the first example, the rebuild keeps two edges that weigh 2. That looks cheaper than 4, but vertex 3 is cut off. So `weight` counts the edges first, and calls an unfinished tree endlessly heavy.

### Cost

Let `m` be the number of edges. We sort once, then build at most `2m + 1` trees. Each build reads all `m` edges and walks from both ends of each one up to a root. Every walk leaves shortcuts behind, so a walk takes O(log n) steps on average.

The total is O(m² log n) time. With 200 edges, that is at most about 80,000 edges read. The sorted order, the parents and the kept edges take O(n + m) space.
