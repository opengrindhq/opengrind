## Search from every vertex

A graph can hold a huge number of cycles, and any of them could be the shortest. Following every route until it comes home would take far too long. We need a way to measure cycles without walking them all.

### How a search measures a cycle

Pick a start and search outward from it, nearest vertices first. This is breadth-first search. It gives every vertex its distance: the fewest edges from the start. It also notes which vertex each one was reached from.

Now suppose an edge `u`–`v` leads to a vertex that already has a distance. There are two cases:

- `u` was reached from `v`. This is the edge we came in on, seen from its other end. Skip it.
- Otherwise, two routes from the start meet at this edge. Go out along one, across, and home along the other. That takes `distance[u] + distance[v] + 1` edges.

The picture below runs one search on the first example, from vertex 0. Watch the edge between 3 and 4.

<figure data-figure="one-search"></figure>

The search measures 7, but the triangle has only 3 edges. Vertex 0 is not on the triangle. Both routes begin with the same two edges, and those are counted twice.

### Let every vertex be the start

From a vertex on the triangle, the two routes share nothing, so the length is right. But we don't know which vertices are on the shortest cycle. So search from every vertex, and keep the smallest length.

The picture below does this on the same graph. Watch the "shortest" column fall as the start gets closer to the triangle.

<figure data-figure="every-start"></figure>

If no search ever finds two routes meeting, there is no cycle, and the answer is `-1`.

### Why it's correct

**No length is too small.** Two routes meet at an edge that neither of them uses. Take off the part they share at the beginning. What is left, with that edge, is a real cycle, and it is no longer than the length we measured.

**One length is exact.** Take a start on the shortest cycle, and say that cycle has `L` edges. The edges that first reached each vertex never form a cycle. So at least one edge `u`–`v` of the shortest cycle is not one of them, and the search measures it. Going round the cycle one way leads from the start to `u`, and the other way leads to `v`. Those two walks use the other `L - 1` edges. The distances are no longer than the walks, so the length is at most `L`. It can't be less, so it is `L`.

### Traps

Without the check for the edge we came in on, every edge looks like a cycle of length 2. `plain-path` has no cycle, and that mistake returns 2.

The distances must also be cleared for each start. With numbers left over from earlier searches, routes seem to meet where they don't. `tail-then-triangle` then returns 1.

One walk that goes as deep as it can, and subtracts depths when an edge leads back, is not enough either. Depth on that walk is not the fewest edges from the start. In `cycles-share-an-edge` it finds the cycle of 4 edges and misses the triangle.

### Cost

Let `m` be the number of edges. One search takes each vertex once and looks along each edge twice, so it costs O(n + m). There are `n` searches, which makes O(n × (n + m)) time. With 1,000 vertices and 1,000 edges, that is a few million steps.

The neighbour lists take O(n + m) space. Each search adds two numbers per vertex and a queue.
