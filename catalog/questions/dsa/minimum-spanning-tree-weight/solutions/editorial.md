## Take edges cheapest first, skipping loops

Light edges are the ones we want, but a light edge can still be a waste.

A spanning tree of `n` nodes always has `n - 1` edges. So we could list every set of `n - 1` edges and keep the lightest one that connects the graph. That is correct, but the number of sets is far too large, even for 30 nodes.

What about simply taking the `n - 1` cheapest edges? The picture below tries that on the fourth example. Watch the edge of weight 4.

<figure data-figure="cheapest-only"></figure>

The edge closed a loop. Its two nodes were already connected, so it used up a place and connected nothing new. On `cheap-triangle` the same mistake returns 3, and the answer is 12.

So think in groups. A group is a set of nodes connected by the edges kept so far, and at the start every node is alone. An edge is useful only if it joins two different groups.

**Sort the edges by weight and walk them once: keep each edge that joins two groups, and skip the rest.** A skipped edge never needs a second look, because groups only grow. This is Kruskal's algorithm.

### Why the cheapest join is safe

Could keeping the cheapest join cost more later? Take any spanning tree that has the edges kept so far, but leaves that edge out. The picture below adds the edge to it.

<figure data-figure="swap"></figure>

The swap keeps every node connected and never costs more. So some cheapest spanning tree contains the edge we keep. This holds at every step, so the finished set is a cheapest tree too.

### Telling groups apart

For each edge we ask one question: are its two nodes in the same group? To answer it, each node points at a parent in its group. A node that is its own parent is a root, and the root names the group.

- **Two different roots:** two groups. Keep the edge, and point one root at the other.
- **The same root:** one group. Skip the edge.

This structure is called union-find. The picture below runs the whole walk on the same example. Watch the edge of weight 4 again: this time it is skipped, and the edge of weight 8 gets its place.

<figure data-figure="cheapest-first"></figure>

Always join the roots, not the two nodes themselves. The edge 1–3 shows why. Pointing node 1 at node 3 would leave nodes 0 and 2 behind in a group of their own. The edge of weight 9 would then look useful, and the code would return 29, not 20.

### Cost

Let `V` be the number of nodes and `E` the number of edges. Sorting takes O(E log E) time. Each edge then costs two walks up to a root. On the way up, the code points each node it passes at its grandparent, which keeps later walks short. So the total stays O(E log E). The sorted edges and the parents take O(V + E) space.
