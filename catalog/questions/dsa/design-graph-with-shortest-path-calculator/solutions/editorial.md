## Shortest-path search from the start node on every query

The cheapest route can have more edges than a dearer one, so we can't judge it by its length. And the graph keeps growing between queries.

We could list every route from `node1` to `node2` and take the cheapest. But the number of routes explodes as nodes are added. We need a search that looks at each edge once.

### Why old answers can't be kept

It is tempting to work out each answer once and keep it for the next time the same query comes. The picture below runs that version on the test `stale-answer`. Watch the kept answer while two edges arrive.

<figure data-figure="stale"></figure>

A new edge can open a first route, or a cheaper one, between nodes far from it. So we keep only the edges, and search again on every query.

### Which cost is final

For each node, keep the cheapest cost found so far. The start is at 0 and every other node is at infinity (∞, no route found yet). A node is waiting until its cost is final. When it is, we settle the node.

The waiting node with the smallest cost can be settled now. Any other way into it comes through another waiting node, which already costs as much or more. Edges have positive costs, so that way can only end up dearer.

Then try the edges that leave the settled node. If its cost plus the edge's cost is lower than what a neighbour has, write the lower one. Pick the smallest waiting cost again, and repeat.

The picture below answers one query this way on the fourth example. Watch node 3, the node asked for. It gets 12 first, and falls to 9 before it is settled.

<figure data-figure="settle"></figure>

This is Dijkstra's algorithm.

### Putting it in the class

The search needs the edges that leave a node, so the class keeps one list of them for each node. Adding an edge appends to one list. The picture below runs all the calls of the first example.

<figure data-figure="fresh"></figure>

### Why it is correct, and what breaks it

Every settled cost is final, by the argument above. A node no route reaches never gets a cost, so the search ends with it at ∞ and the query returns -1.

It is safe to stop early once the target is settled, but not when it first gets a cost. On `cheaper-detour` the direct edge gives the target 9 at once, and the right answer is 6. Edges run one way, too. Storing each edge in both directions finds a route on `one-way-street` where none exists.

### Cost

Finding the smallest waiting cost scans all `n` nodes, once for each node settled. That is O(n²). Each of the `E` edges is tried at most once. So a query takes O(n² + E) time, about 20,000 steps in the largest graph allowed. `add_edge` takes O(1).

The edge lists take O(n + E) space, and a query adds O(n).

A min-heap hands back its smallest item quickly, and can replace the scan. A query then takes O((n + E) log n). That is better when nodes have few edges. In a graph with almost every edge present, the plain scan does as well.
