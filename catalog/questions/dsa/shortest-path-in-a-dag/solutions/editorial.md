## Relax until nothing changes

Start with vertex 0 at distance 0. Go through every edge in turn. When an edge gives a shorter distance to its end, take it. Keep going through the edges until a full pass changes nothing. Each pass costs O(E), and a bad edge order can need up to V passes, so the time is O(V * E). The distances take O(V) space. This is correct, but at 50,000 vertices a bad order is far too slow.

## Relax in topological order

Put the vertices in an order where every edge points forward. Kahn's method does this: keep a queue of vertices with no unprocessed edges pointing into them, and take them one at a time. Each vertex joins the order once all its incoming edges have been counted.

Then go down the order once. When a vertex is taken, its distance is final, because every edge into it comes from a vertex earlier in the order. Relax each outgoing edge, keeping the smaller total. Time is O(V + E), and space is O(V + E).

Take the first example, `n = 4` with edges `0 to 1 (2)`, `0 to 2 (5)`, `1 to 2 (1)`, `2 to 3 (3)`. Vertex 0 has no edges in, so it comes first. Then 1, then 2 and then 3. Vertex 0 at 0 gives vertex 1 distance 2 and vertex 2 distance 5. Vertex 1 at 2 gives vertex 2 the total 2 + 1 = 3, which beats 5. Vertex 2 at 3 gives vertex 3 the total 3 + 3 = 6. The answer is `[0, 2, 3, 6]`.
