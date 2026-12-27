## Breadth-first search for each query

One query alone is easy. The trouble is that every query has its own limit, so every query sees a different set of edges.

Start with the simplest way. For one query, drop every edge that isn't below the limit. Then search outward from `p` over the edges that are left, one ring of neighbours at a time. This is breadth-first search. If it reaches `q`, the answer is true.

The picture below does this for each query of the first example. The grid has a row for each query and a column for each edge. Green cells are the edges that query may use.

<figure data-figure="each-query"></figure>

It is correct, because each search follows exactly the allowed edges. But it learns nothing from one query to the next. With `Q` queries, `n` nodes and `E` edges, it takes O(Q × (n + E)) time. At 100,000 of each, that is about 20 billion steps. The space is O(n + E), for the lists of neighbours.

## Add edges by distance, answer queries by limit

We are free to answer the queries in any order, as long as each answer goes back to its own place. So which order would let one query reuse the work of another?

Take the smallest limit first. **An edge below one limit is also below every larger limit.** So once an edge is allowed, it stays allowed. Going from one query to the next, we only add edges and never remove one.

Sort the edges by distance as well. Then the new edges for each query are simply the next ones in the list. The picture below shows the same grid with both lists sorted. Watch the green cells: each edge is added once.

<figure data-figure="sorted-limits"></figure>

Now we need to know whether `p` and `q` are connected by the edges added so far. We don't need the route, only the group each node belongs to.

Let every node point at a parent. A node that is its own parent is a root, and the root names its group. To join an edge, follow parents from both ends to their roots, then point one root at the other. This structure is called union-find. Two nodes have a route between them exactly when they lead to the same root.

The picture below joins the edges and answers the queries in limit order. Watch where each answer is written.

<figure data-figure="groups"></figure>

### Why nothing is missed

When a query is answered, every edge below its limit has been joined, and no other edge has. So the groups are exactly the nodes that can reach each other under that limit.

The limit is strict. Joining edges with `<=` lets in an edge that is equal to the limit. On `edge-equals-limit`, nodes 1 and 2 are joined by an edge of distance 9. With `<=`, the query from 0 to 2 with limit 9 wrongly gives true.

Point root at root, not node at node. If the code sets `parent[u]` instead, `u` leaves its old group behind. On `star-graph`, node 0 is an end of every edge, so each new edge would cut it off from the last one.

### Cost

Sorting takes O(E log E) for the edges and O(Q log Q) for the queries. After that, each edge is joined once and each query finds two roots.

While climbing to a root, the code points each node it visits at its grandparent, so later climbs are shorter. A climb then costs O(log n) on average. The total is O(n + (E + Q) log(n + E + Q)) time. The parents, the sorted lists and the answers take O(n + E + Q) space.
