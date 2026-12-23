## Relax until nothing changes

The path with the fewest edges may not be the shortest, because edges have weights. So the first distance we find for a vertex may be too high.

The simplest way is to keep correcting. Write 0 for vertex 0 and -1, meaning no route yet, for the rest. Then try every edge. If the distance at its start plus its weight beats the distance at its end, write the smaller total. This is called relaxing the edge.

One pass over the edges may not be enough. An edge can be tried before the distance at its start is right. The picture below runs the fourth example, one whole pass at each step. Watch vertex 1: it gets 9 in the first pass and 7 only in the third.

<figure data-figure="passes"></figure>

When a pass changes nothing, no edge can improve any distance, so all of them are right.

How many passes can that take? With `V` vertices, a path has at most `V - 1` edges. Each pass gets at least one more edge of every shortest path right. So there are at most `V` passes over `E` edges, which is O(V × E) time. The distances take O(V) space. A chain of 50,000 edges in a shuffled order needs thousands of passes, which is too slow.

## Relax in topological order

We want to try each edge only once, when the distance at its start is already right. So which vertex should go first?

Going by vertex number doesn't work. An edge may run from a larger number to a smaller one. The picture below shows it fail on the test `ordered-chain`.

<figure data-figure="by-number"></figure>

A vertex must wait for every vertex with an edge into it. So we need an order in which every edge points forward. The graph has no cycles, so there is always one. It is called a topological order.

To build it, count the edges into each vertex. A vertex with a count of 0 waits on nothing, so it goes in a queue. Take the front vertex, add it to the order and tick off the edges that leave it. This is Kahn's algorithm. In the picture below, vertex 1 joins the queue only after vertices 0 and 2 are both taken.

<figure data-figure="line-up"></figure>

Now go down that order once and relax the edges that leave each vertex. The picture below does this on the same example. Vertex 1 is not used while it holds 9. By its turn it has dropped to 7.

<figure data-figure="settle"></figure>

### Why it is correct

When we take a vertex, every edge into it comes from a vertex taken earlier. Those distances were final, and their edges have all had their try. An unreached vertex has nothing to offer. So the smallest total is already written, and nothing later can change it.

A vertex that still holds -1 at its turn can't be reached from vertex 0. In the example that is vertex 4. Skip it. Adding a weight to its -1 would give vertex 2 a distance from a path that doesn't exist.

Never use vertex 4's place in the order as a sign that it is reachable. The order holds every vertex, and only the distances say which ones vertex 0 reaches.

### Cost

Each edge is looked at no more than three times: when it is counted, ticked off and relaxed. Each vertex is taken once for the order and once for the distances. That is O(V + E) time. The lists of outgoing edges, the counts, the queue and the order take O(V + E) space.
