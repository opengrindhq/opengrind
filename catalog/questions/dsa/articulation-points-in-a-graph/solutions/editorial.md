## Remove each vertex and count

Count the connected pieces of the graph first. Then remove each vertex in turn, along with its edges, and count again. A vertex is in the answer when the count goes up. Each count walks the whole graph, so the total is O(V * (V + E)) time and O(V + E) space. That is fine for small graphs and too slow for 10,000 vertices.

## Low-link walk

Walk the graph with a depth-first search, starting a new walk from every vertex not yet reached. Give each vertex an entry number, the order it is first reached. For each vertex, keep `low`: the smallest entry number its subtree can reach with one edge that is not the tree edge it came in on.

A vertex that is not a walk start is a cut point when one of its children has `low` at least its own entry number. That child cannot get back above the vertex, so removing the vertex cuts it off. A walk start has no parent, so it is a cut point when it has two or more children.

Skip the edge you came in by by its index, so that parallel edges still count as a way back. Time is O(V + E), and space is O(V + E).

Take the first example, `n = 5` with edges `[0,1], [1,2], [2,0], [2,3], [3,4]`. The walk starts at 0 (entry 0), goes to 1 (entry 1) and then to 2 (entry 2). From 2 the edge back to 0 gives `low[2] = 0`. Vertex 3 has entry 3, and its child 4 has entry 4 with no way back, so `low[4] = 4`. Since 4 is at least the entry 3 of vertex 3, vertex 3 is a cut point. Child 3 has `low[3] = 3`, which is at least the entry 2 of vertex 2, so vertex 2 is a cut point too. The answer is `[2, 3]`.
