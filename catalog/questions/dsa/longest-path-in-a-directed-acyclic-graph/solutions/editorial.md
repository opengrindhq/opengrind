## Order the vertices, then push distances forward

Many paths can lead to the same vertex, and only the longest one counts. A short route is easy to find first, and it hides the long one.

We could follow every path from the source and keep the longest. That is correct, but the number of paths can explode. Each fork that joins up again doubles it, so 30 forks in a row make about a billion paths.

### Why the first route isn't enough

A breadth-first search visits each vertex only once, so it is fast. But it gives a vertex its distance from the first route that arrives, which is the shortest one.

The picture below runs it on the fourth example. Watch vertex 5: it gets 1 at the first step, and the longer routes come too late.

<figure data-figure="first-route"></figure>

### Wait for every edge in

The longest path to a vertex ends with some edge into it. So its distance is one more than the largest distance among the vertices that point at it. Those distances must be final first.

So each vertex must wait for every vertex with an edge into it. We need an order in which every edge points forward. The graph has no cycles, so there is always one. It is called a topological order.

To build it, count the edges into each vertex. A vertex with a count of 0 waits on nothing, so it goes in a queue. Take the front vertex, add it to the order and tick off the edges that leave it. This is Kahn's algorithm.

<figure data-figure="line-up"></figure>

Start the queue with every vertex whose count is 0, not only the source. In the picture, vertex 0 waits on vertex 6, which the source can't reach. If 3 and 6 never had a turn, vertices 0 and 5 would wait forever. On the test `waits-on-unreached` that mistake returns 1, but the answer is 2.

### One pass down the order

Give the source 0 and every other vertex -1, meaning no route yet. Then go down the order once. Each vertex offers its neighbours one more than its own distance, and each neighbour keeps the larger of the offer and what it has.

In the picture below, vertex 5 gets 1, then grows to 3, then turns down an offer of 2.

<figure data-figure="carry"></figure>

Working out each vertex's best value from finished ones like this is called dynamic programming.

### Why it is correct

When we take a vertex, every edge into it comes from a vertex taken earlier. Those distances were final, and each has made its offer. So the largest offer is already written, and nothing later can change it.

A vertex that still holds -1 at its turn can't be reached, so it must offer nothing. Without that check, -1 + 1 = 0 would start a path at a vertex the source never reaches. On the second example the code would then return 2, but the answer is 1.

### Cost

Each edge is looked at three times at most: when it is counted, ticked off and used for an offer. Each vertex is taken once in each pass. With `V` vertices and `E` edges, that is O(V + E) time. The lists of outgoing edges, the counts, the queue and the order take O(V + E) space.
