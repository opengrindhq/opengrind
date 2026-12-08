## Order first, then push distances forward

Every edge is a one-way step, and the graph has no cycles. So the vertices can be lined up in an order where every edge points from an earlier vertex to a later one. Build that order first. It takes O(V + E) time.

Then walk the order. The source starts at distance 0, and every other vertex starts with no distance yet. When you reach a vertex that has a distance, look at each edge leaving it. Each neighbour's distance becomes the larger of its current value and one more than this vertex's distance.

One pass is enough. When a vertex is reached in this order, every edge into it has already been handled, so its distance can't change after that.

Walk through the first example: 6 vertices numbered 0 to 5, with edges 0 to 2, 2 to 3, 3 to 5, 0 to 1 and 1 to 4, and source 0. One order that works is 0, 2, 1, 3, 4, 5.

| Vertex | Distance | Edges followed | New distances |
|---|---|---|---|
| 0 | 0 | 0 to 2, 0 to 1 | vertex 2 gets 1, vertex 1 gets 1 |
| 2 | 1 | 2 to 3 | vertex 3 gets 2 |
| 1 | 1 | 1 to 4 | vertex 4 gets 2 |
| 3 | 2 | 3 to 5 | vertex 5 gets 3 |
| 4 | 2 | none | none |
| 5 | 3 | none | none |

The largest distance is 3, at vertex 5, so the answer is 3.

Two tempting ideas fail. A breadth-first search finds shortest distances, so on a graph with a short shortcut it reports too little. Following only the first edge out of each vertex misses the other branches.

Complexity: O(V + E) time to build the order and make one pass over the edges, and O(V + E) space for the adjacency lists.
