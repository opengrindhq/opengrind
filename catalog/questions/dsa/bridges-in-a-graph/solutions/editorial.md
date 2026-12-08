## Remove each edge and check

Take one edge out and walk the graph from vertex 0. If some vertex can no longer be reached, the edge was a bridge. Do this for every edge. Each check costs O(V + E), and there are E edges, so the total is O(E * (V + E)) time and O(V + E) space. That is fine for small graphs and far too slow at 10,000 edges.

## Low-link walk

Walk the graph once with a depth-first search. Give each vertex an entry number, the order it is first reached. For each vertex, keep `low`: the smallest entry number it can reach from its subtree using one edge that is not the tree edge it came in on.

A tree edge from `v` to a child `to` is a bridge when `low[to]` is greater than the entry number of `v`. Then nothing below `to` can get back to `v` or above it, so cutting that edge splits the graph.

Skip the edge you came in by by its index, not by its far vertex. That way a second copy of the edge still counts as a way back. Time is O(V + E), and space is O(V + E).

Take the first example, `n = 4` with edges `[0,1], [1,2], [2,0], [2,3]`. The walk starts at 0 (entry 0), goes to 1 (entry 1), then 2 (entry 2). From 2 the edge back to 0 gives `low[2] = 0`. Vertex 3 is reached with entry 3 and has no way back, so `low[3] = 3`. Since 3 is greater than the entry 2 of vertex 2, the edge `[2, 3]` is a bridge. The triangle's edges are not, because each child reached an entry of 0 or 1 or 2 at most, which is not above its parent's entry.
