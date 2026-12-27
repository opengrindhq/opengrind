## Cheapest tree, then price each swap

Finding the cheapest spanning tree is a known task. The hard part is the next total up, because a graph can have far too many spanning trees to list. With 300 vertices and 2,000 edges, nobody can try them all.

Trees that tie with the cheapest make it harder. The answer must cost strictly more, so another tree of the same cost doesn't count.

**We only need trees that are one swap away from the cheapest one: one edge comes in, one edge goes out.**

### Build the cheapest tree

Sort the edges by weight and read them once. Keep an edge if it joins two groups of vertices. Leave it out if both its ends are already in one group.

<figure data-figure="build"></figure>

This is Kruskal's algorithm. The groups are kept with union-find: each vertex points at a parent, and the last parent, the root, names the group. We keep the left-out edges in a list, because every other tree needs at least one of them.

### Swap one edge

Add a left-out edge and it closes exactly one loop. The rest of that loop is the tree's path between the edge's two ends. Drop any edge of that path and we have a spanning tree again.

<figure data-figure="one-swap"></figure>

A swap costs the weight that comes in, minus the weight that goes out. Call that its price. A left-out edge is never lighter than an edge on its path, or the build would have kept it first. So no price is below zero.

### Why one swap is enough

Any other tree can be reached from the cheapest by swaps. Each new edge is paired with one old edge, and each pair is a valid swap by itself.

<figure data-figure="one-is-enough"></figure>

If the other tree costs strictly more, at least one of its swaps has a price above zero. Make only that swap. The result costs more than the cheapest tree, and no more than the other tree. So the answer is always one swap away.

### Find what to drop

For each left-out edge, we want the heaviest edge on its path. But if that edge weighs the same as the one coming in, the swap is free. Then we want the next lighter weight on the path. So we read the whole path and keep its two largest different weights.

To read a path, hang the tree from vertex 0. Each vertex stores its parent in the tree, the weight of the edge up to it, and its depth. The deeper of the two ends climbs one edge at a time until both stand on the same vertex.

<figure data-figure="climb"></figure>

Always move the deeper end. The shallower one could climb past the place where they should meet.

### Price every left-out edge

Now each left-out edge gives its cheapest useful swap. Watch edge 2–4. It ties with the heaviest edge on its path, yet it gives the answer.

<figure data-figure="prices"></figure>

The smallest price is added to the cheapest cost. If no left-out edge has a lighter edge on its path, every spanning tree costs the same, and we return -1.

### Two easy mistakes

**Counting a free swap.** Three edges of weight 1 in a triangle have no second-best total. Code that always drops the heaviest edge returns the cheapest cost again.

<figure data-figure="free-swap"></figure>

**Giving up on a tie.** With weights 1, 2 and 2 in a triangle, the left-out edge ties with the heaviest on its path. Skipping it returns -1. Dropping the edge of weight 1 gives the right answer, 4.

### Cost

Let `V` be the number of vertices and `E` the number of edges. Sorting takes O(E log E) time. In the build, walking up to a root can take `V` steps. So can the climb for a left-out edge. That makes O(E log E + E × V) in all. At the largest size, E × V is 600,000. The tree and the edge lists take O(V + E) space.
