## Count the edges, then walk and fit the loops in

Any single step is easy: take an edge you haven't used. The hard part is that an early choice can leave edges behind, and you find out only when you are stuck.

The simplest way is to try every unused edge at every step, and undo when stuck. It is correct, because it tries every walk. But each node can offer several edges, so the number of walks can grow exponentially with the number of edges. A hundred edges is far too many.

We need two facts: where the walk can start, and what being stuck tells us.

### Where the walk starts

The number of edges at a node is its degree. Each time a walk passes through a node, it uses two edges, one in and one out. So a node with an odd degree can't only be passed through. It has to be an end of the walk.

The picture below counts the edges of the fourth example. Watch which nodes are still orange at the end.

<figure data-figure="count-edges"></figure>

Two odd nodes are the two ends, so start at either. With no odd nodes, the walk ends where it began, and any node that has an edge can be the start.

With more than two odd nodes there is no walk. The second example shows it.

<figure data-figure="four-odd"></figure>

### Stuck means the end

Now walk from the start, taking any unused edge. At an even node you can't get stuck, unless it is the start: each edge in leaves an edge to go out by. So the first place you get stuck is the end of the walk. With no odd nodes, that is the start again. Write that node in the last slot.

Then step back along the path. A node with no unused edge goes in the next slot to the left. A node that still has one starts a loop. That loop has to come back to the same node, so it fits in right there.

In the picture below, the walk goes to node 2 too early. Watch the loop through 3 and 4 fill the gap in front of it.

<figure data-figure="from-the-end"></figure>

The code keeps the path so far in a stack, a list where you add and remove at the same end. That list is `pending`. Finished nodes go into `walk`, which runs from the last node to the first, so we reverse it. A walk that uses every edge once is called an Eulerian path, and this way of building it is Hierholzer's algorithm.

### Check that every edge was used

The degrees can all be even while the graph is in two pieces. The picture below runs a version without a final check on two separate triangles, the test `two-triangles`.

<figure data-figure="two-pieces"></figure>

So the last lines of the code compare lengths. A walk over `m` edges lists `m + 1` nodes. If ours is shorter, some edges were out of reach, and the answer is `[-1]`.

### Why it is correct

Every two nodes next to each other in the finished walk are joined by an edge the path really took. No edge is used twice, because taking it marks it as used from both ends. A node is written only when it has no unused edge, so every edge the start can reach is in the walk.

The start matters. On `example-1`, starting at node 0 gives 0, 1, 2, 3, 0, but no edge joins 3 and 0. Only nodes 2 and 3 have an odd degree there.

### Cost

For `n` nodes and `m` edges, building the lists and counting takes O(n + m). Each edge is taken once and each slot is written once. `ptr` remembers how far each node's list has been read, so no list is read twice. The time is O(n + m), and the lists, the stack and the walk take O(n + m) space.
