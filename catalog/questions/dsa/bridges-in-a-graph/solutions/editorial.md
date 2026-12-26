## Remove each edge and check

You can't judge an edge by its ends. A dead end always hangs on a bridge, but a bridge can also join two busy vertices. In the test `two-triangles`, one edge joins two triangles. Neither end is a dead end, yet cutting that edge splits the graph.

What matters is whether some other route joins the two ends. So test it directly. Take one edge out and search from vertex 0. If the search misses a vertex, the edge was a bridge. Put it back and try the next one.

<figure data-figure="remove-each"></figure>

One starting vertex is enough. If vertex 0 reaches every vertex, any two of them have a path through it.

But each edge costs a search of the whole graph. With `V` vertices and `E` edges, that is O(E × (V + E)) time. At 10,000 of each, it is about 200 million steps, too slow for the limit. The space is O(V + E).

## One walk that looks for a way back

Every edge that was safe to cut lies on a cycle: the rest of the cycle is the other route. A bridge is an edge on no cycle. One depth-first walk can find that out for every edge.

Walk from vertex 0, always going deeper before trying the next edge. Give each vertex a number when the walk first reaches it. The vertices from 0 down to where you stand are the path, and a smaller number on the path means higher up.

When the walk goes down an edge from `v` to a new vertex, ask one question. Can that vertex, or anything below it, get back to `v` or higher without this edge?

To answer it, each vertex keeps a low: the smallest number its part can get back to. It starts as the vertex's own number. It falls in two ways:

- The vertex has another edge to one higher on the path. Take that vertex's number, if it is smaller.
- A vertex below it is finished. Take that vertex's low, if it is smaller.

If the low below an edge is more than the number above it, the edge is a bridge. Watch the two compared cells each time a vertex finishes.

<figure data-figure="one-walk"></figure>

### Why the comparison is right

Suppose a vertex finishes with a low above the number of `v`. Then no other edge from its part leads to `v` or higher. Nor can one lead sideways into another part: the walk would have crossed it while inside the first part. So the edge from `v` is the only way out, a bridge.

If the low is equal or smaller, another edge gets back to `v` or past it. That closes a cycle through this edge.

Equal is not a bridge. In a square, vertex 1 finishes with low 0, the number of vertex 0. The cycle comes back to vertex 0 itself. Testing with `>=` reports edge 0–1 in the test `square-cycle`, where the answer is empty.

### Two copies of one edge

The edge you came in by is not a way back. But a second copy of it is. So skip that one edge by its place in the list, not every edge to the vertex you came from.

<figure data-figure="two-copies"></figure>

Skipping by vertex loses the second copy. The next picture runs that mistake on the same graph, the test `parallel-trap`.

<figure data-figure="skip-by-vertex"></figure>

### Cost

Each vertex is entered once, and each edge is looked at from both ends. That is O(V + E) time. Sorting the bridges at the end adds at most O(V log V), since there are fewer bridges than vertices. The lists of neighbours take O(V + E) space, and the calls go at most `V` deep. The low is usually called the low-link value, and this is Tarjan's algorithm for finding bridges.
