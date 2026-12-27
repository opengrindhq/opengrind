## Shortest routes with leftover room

Finding one route from the source to the sink is easy. The hard part is that routes share links, so a route that looks fine now can block a better plan.

### First try: send, and never take back

Find any route where every link has room. Its tightest link decides how much fits, so send that much. Repeat until no route has room.

The picture below does this on the fourth example. The table shows what each link carries and how much room it has left. Watch link 3 → 5.

<figure data-figure="one-way"></figure>

It stops at 4, but 6 units can get through. The first route took all of link 3 → 5. Node 2 has no other way on, so its units are stuck. Trying every order of routes would find the best plan, but there are far too many orders.

### Let a later route take units back

Node 1 had a choice, and node 2 did not. If node 1 sends fewer units to node 3, node 2 can fill their place. The picture below shows the same network before and after that change.

<figure data-figure="swap"></figure>

Node 3 can't tell the difference: it still gets 3 units and sends on 3. Node 1 sends out as much as before, but by another link.

So a search may also go backwards over a link, as long as units run on it. Going backwards means taking those units back. In the code, `residual[u][v]` is the room from `u` to `v`. Sending `push` units along a link lowers its room by `push`, and raises the room the opposite way by `push`. This leftover room is called the residual graph, and a route through it is an augmenting path.

### The whole run

Search for a shortest route with room, send what its tightest link allows, and repeat. The picture below shows one search at each step. In the third, watch link 1 → 3 lose units while the total grows.

<figure data-figure="rounds"></figure>

A breadth-first search finds the shortest route, because it reaches nodes in order of distance. `parent` remembers where each node was reached from, so the route is read back from the sink.

Using shortest routes for this is the Edmonds-Karp algorithm.

### Why it is correct

Every step keeps a legal plan: no link is overfull, and no node keeps units.

When the last search fails, split the nodes into those it reached and the rest. Every link from the first group to the second is full. No units come back the other way, or the search could have followed them backwards. So the total sent equals what those full links can carry. Every plan must cross them, so none can send more. A set of links that separates the source from the sink like this is a minimum cut.

The near-miss is to leave out the line that raises the opposite room. Shortest routes alone don't save you: on the fourth example that version returns 4.

### Why shortest routes

Any route with room gives the right answer in the end. But an unlucky choice can cross a link of capacity 1 every time, and send one unit a round. With large capacities that takes thousands of rounds.

Shortest routes prevent this. Each round fills at least one link. Before that link can fill again, units must be taken back over it. By then its start is at least two links further from the source. A distance is always below V, the number of nodes, so each link fills at most about V / 2 times.

### Cost

With E links, that makes O(V × E) rounds. Each search scans a row of the matrix for every node, which is O(V²). The total is O(V³ × E) time. That is a worst case, and real runs need far fewer rounds. The copy of the matrix takes O(V²) space.
