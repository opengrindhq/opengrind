## Remove each edge and check the rest

Go through the edges from last to first. Remove one, then check whether every node can still be reached from node 1. The first edge whose removal leaves the graph connected is the answer.

Removing an edge on the loop keeps the graph connected. Removing any other edge cuts off part of it, so that check fails. With n edges and an O(n) check each time, this takes O(n²) time and O(n) extra space. At 1,000 nodes it is about a million steps, so it is a valid answer, but it never uses the fact that the graph has exactly one loop.

## Join nodes in input order with union-find

Give every node a root, which starts as itself. Walk the edges in input order. For each edge, find the root of each end. If the roots match, the two ends are already connected, so this edge closes the loop and is the answer. Otherwise, point one root at the other to join the two groups.

Why this gives the last loop edge: the other edges on the loop only link a path, so the loop closes exactly when its last edge arrives. That edge is the first one in input order whose ends are already connected, and it is the last of the loop's edges in the input.

On the first example, `[[1, 4], [2, 4], [3, 4], [2, 3], [1, 5]]`:

| Edge | Roots of the two ends | Action |
|---|---|---|
| [1, 4] | 1 and 4 | different, point root 1 at 4 |
| [2, 4] | 2 and 4 | different, point root 2 at 4 |
| [3, 4] | 3 and 4 | different, point root 3 at 4 |
| [2, 3] | 4 and 4 | same, so this edge closes the loop: answer [2, 3] |

Finding a root follows parent links up to the top. Halving the path on the way keeps these walks short: over all n edges the total is O(n log n) time in the worst case and close to linear in practice, with O(n) extra space.
