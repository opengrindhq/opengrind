## Sweep all edges until nothing changes

Start with every distance unknown, except vertex 0, which is 0. Go through the edge list. For each edge, if one end has a known distance that gives the other end a shorter one, take it. Repeat full sweeps until a sweep changes nothing.

This is correct, because every distance only goes down and never goes below the true answer. But one sweep may only settle one more step along a long chain. A chain needs about as many sweeps as its length, and each sweep looks at every edge. The approach works, but it does more work than the layered search below.

## Breadth-first search from vertex 0

Every edge has the same length, so search in layers. Start a queue with vertex 0 at distance 0. Take the next vertex from the front, and look at its neighbors. Any neighbor not yet given a distance gets the distance of the current vertex plus 1, and joins the back of the queue.

Layers come out in order. Every vertex at distance 1 is queued before any vertex at distance 2, so the first time a vertex is reached is its shortest distance. Later arrivals can be ignored.

Walk through example 1, `n = 4`, edges `[0, 1], [1, 2], [0, 3], [3, 2]`:

- Vertex 0 gets distance 0. The queue is 0.
- Take 0. Its neighbors 1 and 3 get distance 1. The queue is 1, 3.
- Take 1. Its neighbor 2 gets distance 2. The queue is 3, 2.
- Take 3. Its neighbor 2 already has a distance, so nothing changes.
- Take 2, which has no new neighbors.

The result is `[0, 1, 2, 1]`. Each edge is looked at twice, and each vertex is queued once, so the time is O(n + E). Space is the neighbor lists and the distances.
