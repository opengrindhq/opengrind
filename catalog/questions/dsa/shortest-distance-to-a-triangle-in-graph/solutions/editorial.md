## Strip hanging nodes, then search outward from the triangle

Every distance is measured to the triangle, but the input never says which three nodes form it.

The slow way is to handle each node alone. Walk outward from it until you meet the triangle, and count the edges. Even if we knew the triangle, a long line of `n` nodes would cost about `n` steps for each node. For 100,000 nodes that is billions of steps.

So we do two jobs, once each: find the triangle, then measure every distance in one walk.

### Counting neighbours is not enough

A triangle node has the other two as neighbours. It is tempting to take every node with two neighbours or more. The picture below does that on a triangle with a line hanging off it.

<figure data-figure="count-fooled"></figure>

Nodes in the middle of the line have two neighbours as well, so they get distance 0. The count alone can't tell them apart.

### Remove what can't be on the triangle

Look at the end of the line instead. A node with one neighbour is called a **leaf**. It can't be on the triangle, so remove it. Its neighbour now has one fewer, and may become a leaf too. The line comes apart from its end.

The picture below does this on the first example. Watch node 3. It starts with two neighbours, then becomes a leaf when node 4 goes.

<figure data-figure="remove-leaves"></figure>

A triangle node never becomes a leaf, because the other two never leave. Every other node with an edge does go. Suppose one stayed. It still has two neighbours that stayed, or it would have become a leaf. The same is true of each of them. So walk from it through nodes that stayed, never turning straight back. If one way leads to the triangle, take the other. The walk can always go on, so it must come back to a node it has seen. That is a second cycle, and the graph has only one.

A node that never had an edge is not a leaf, so it is never removed. That is why the code asks for two neighbours at the end, not only for nodes that are still here.

### Walk outward from all three

Put all three triangle nodes in a queue at distance 0. Take the node at the front. Each neighbour without a distance gets one more than it, and joins the back.

<figure data-figure="walk-outward"></figure>

This is a breadth-first search (BFS), which visits nodes in order of distance. Starting from several nodes at once makes it a multi-source BFS. Nodes at distance 1 all leave the queue before any at distance 2. So the first distance a node gets is its shortest to any triangle node.

Starting from only one triangle node is wrong. From node 0, node 2 would get 1 instead of 0, and the line behind it would be off by one as well.

### Cost

Let `m` be the number of edges. Each node is removed at most once and queued at most once. Each edge is looked at a fixed number of times. That is O(n + m) time. The neighbour lists, the counts and the queue take O(n + m) space.
