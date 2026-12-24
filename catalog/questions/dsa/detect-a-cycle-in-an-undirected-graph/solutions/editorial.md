## Take out each edge in turn

A loop can be any length, and it can sit in any part of the graph. Looking for triangles is not enough. On `square-with-spare-node` the only loop has four nodes.

So ask about one edge at a time. Suppose the edge joins `a` and `b`. Take it out, and search from `a`. If the search still reaches `b`, there is another route between them. That route and the edge together make a loop. If it doesn't, the edge was the only way across, so no loop uses it.

The picture below does this on the fourth example. Watch whether `b` is among the nodes the search reaches.

<figure data-figure="take-out"></figure>

It is correct: every loop has an edge, and taking out that edge leaves the rest of the loop as a route. But each edge starts a whole new search. A graph with no loop has to test them all. With `V` nodes and `E` edges, that is O(E × (V + E)) time. The list of edges and the search take O(V + E) space.

## Walk each part and remember the parent

One walk is enough. An edge closes a loop when there is already another way between its ends, and a walk can tell us that as it goes.

Start at a node, mark it as seen, and put it on a stack, a pile where the last node added is taken first. Take a node `u` and look at each neighbour `v`. If `v` is new, mark it and put it on the stack. The edges that first reached each node join every seen node in this part.

So an edge to a node already seen looks like a second way to it. There is one false alarm. Each edge is listed at both ends, so `u` always sees the node it was first reached from. Call that node its parent. The edge to the parent is the one we came in on, not a second way.

That gives the rule: if `v` is seen and is not the parent of `u`, there is a loop.

The picture below walks the fourth example. The first part has no loop, so the walk starts again at node 3. Watch the last step, where node 5 meets a seen node that is not its parent.

<figure data-figure="walk"></figure>

Taking nodes from a stack like this makes it a form of depth-first search. A queue, where the first node added is taken first, works too. The rule doesn't depend on the order.

### When there is no loop

If the walk runs out of nodes in every part, the answer is `false`. The picture below shows this on the second example, a plain line.

<figure data-figure="no-loop"></figure>

### Why it's correct

When the rule fires, the edges that first reached `u` and `v` already join them, and this edge is not one of those. So there really is a loop.

When it never fires, every edge is the way in to some node. Each node has at most one way in, and its parent was seen before it. Now suppose there were a loop, and take the node on it that was seen last. Both its edges in the loop lead to nodes seen earlier, so both would have to be its way in. It has only one.

Three slips break it:

- Leaving out the parent check returns `true` on `two-joined`, which is a single edge.
- Starting only from node 0 misses the loop in `cycle-on-second-island`.
- Counting edges instead of walking fails on `triangle-with-loose-nodes`. It has fewer edges than nodes, but the loop is there.

### Cost

Each node goes on the stack once, and each edge is looked at once from each end at most. So the time is O(V + E). The marks, the parents and the stack take O(V) space.

A recursive walk follows the same rule. But a line of 10,000 nodes can make it too deep for the call stack, and this loop has no such limit.
