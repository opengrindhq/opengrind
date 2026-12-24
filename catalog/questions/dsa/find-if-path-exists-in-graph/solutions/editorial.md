## Sweep the edges until nothing changes

The edge list says which vertices touch. It doesn't say which are joined by a longer route, and the edges of that route can sit anywhere in the list.

The simplest way is to keep a record of the vertices reached so far, starting with just the source. Go through the edges in order. If one end of an edge is reached, the other end becomes reached too. If a pass changes anything, make another.

The picture below runs this on the fourth example. Watch the edge 3–5, the first in the list. It can only help once 3 is reached, and that happens after the edge has been read.

<figure data-figure="sweeps"></figure>

It is correct. A vertex is marked only when an edge joins it to a reached one, so every mark is a real route. When a pass changes nothing, no edge leads out of the reached vertices.

Stopping after one pass is a mistake. On `three-hop-path` it returns `false`, but the answer is `true`.

The cost depends on the order of the list. If a path is listed from its far end back, each pass reaches just one more vertex. That can take `n` passes over `m` edges: O(n × m) time. The record takes O(n) space.

## Walk outward from the source

Most of those reads are wasted. An edge is useful only when one of its ends has just been reached. So when we reach a vertex, we should look at that vertex's own edges and no others.

For that, first build a list of neighbours for every vertex. Each edge goes into the lists of both its ends, since it can be followed either way.

Next we need the vertices we have reached but not yet looked out from. Keep them on a stack, a pile where the last one added is taken first. Take a vertex, mark each neighbour not seen before, and put it on the stack. If the vertex taken is the destination, return `true`.

The picture below walks the same example. Watch vertex 2: it is a dead end, and the walk simply carries on from 1.

<figure data-figure="walk"></figure>

Following edges with a stack like this is called depth-first search. With a queue, where the first one added is taken first, it is breadth-first search. That takes the vertices in another order, but gives the same answer.

### When there is no route

If the stack runs out before the destination is taken, the answer is `false`. The picture below shows this on the second example.

<figure data-figure="no-route"></figure>

### Why nothing is missed

Suppose there is a route to a vertex we never reached. Follow it from the source. Somewhere it steps from a vertex we reached to one we didn't. But we looked along every edge of every vertex we took, so we would have marked it.

Two slips break the walk. Storing each edge at its first end only returns `false` on `reversed-edge`, where the answer is `true`. Leaving out the marks sends the walk back and forth along an edge forever, as on `example-2`.

### Cost

Building the lists takes O(n + m) time. Each vertex goes on the stack at most once, and each edge is looked at from each end at most once. So the total is O(n + m) time. The lists, the marks and the stack take O(n + m) space.

A recursive walk would also be right, but a path of 200,000 vertices can make it too deep for the call stack. This loop keeps its own stack, so it has no such limit.
