## Let each vertex take a turn as a stop

A query names two vertices. It doesn't say which vertices the cheapest path passes through. The direct edge may cost more than a path with stops, and there may be no direct edge at all.

The plain way is to search the graph again for every query. One search may look at all 5,000 edges. With 100,000 queries, that is half a billion looks at edges, which is too slow. It is also wasteful: with 100 vertices there are only 10,000 different queries to ask.

So work out every answer once, in a table. Cell `dist[i][j]` holds the cheapest cost known from `i` to `j`. Fill it with no stops allowed first:

- a vertex to itself costs 0
- an edge gives its weight, written both ways round; if two vertices share several edges, the cheapest wins
- every other cell is infinity

Now allow stops, one vertex at a time. Say it is vertex `k`'s turn. A path through `k` is a way to `k`, then a way on from `k`. Both costs are already in the table, so each cell needs one check: is `dist[i][k] + dist[k][j]` less than `dist[i][j]`?

The picture below runs the first example. Watch 1 to 4: its new path has two stops, yet it takes one sum.

<figure data-figure="turns"></figure>

This method is called Floyd-Warshall.

### Why nothing is missed

Weights are positive, so a cheapest path never needs to visit a vertex twice. Take the cheapest path between two vertices, and look at the last of its stops to get a turn. By then, the parts on each side of that stop are already at their cheapest in the table. That turn adds them up.

This is why the stop must be the outermost loop. Suppose you pick a start and an end first, then try every stop. Take a chain of edges 1–4, 4–3 and 3–2. When you try 1 to 2, neither 1 to 3 nor 4 to 2 is known yet. The cell stays at infinity and is never tried again. The test `random-big` catches this.

### Answer the queries

Each query now reads one cell. In the first example, the queries read 7, 7 and 5. The picture below does the second example, where some vertices have no path between them.

<figure data-figure="lookups"></figure>

A cell that is still infinity means no path, so return `-1`. The table never holds `-1` itself, since a sum with it would look cheap.

### An edge written one way

The usual slip is to write only `dist[u][v]` and forget `dist[v][u]`. The test `reverse-only-edge` has a single edge and asks for both directions.

<figure data-figure="one-way"></figure>

### Cost

There are `V` turns, and each checks `V × V` cells. At 100 vertices that is a million checks. Reading the `E` edges and the `Q` queries adds one small step for each, so the time is O(V³ + E + Q). The table takes O(V²) space.
