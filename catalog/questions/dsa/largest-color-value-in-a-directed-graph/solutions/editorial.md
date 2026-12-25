## Walk every path

The best path can start at any node, and its color can be any of 26. We don't know either one in advance.

The simplest way is to try everything. From each node, follow every arrow, and keep a count of each color on the walk. When the walk backs up, take the node's color off again. If a walk returns to a node it is still on, that is a loop, so the answer is -1.

The picture below does this on `colors = "bacb"`, where two routes lead from node 0 to node 3. Watch how often node 3 comes back.

<figure data-figure="every-walk"></figure>

No path is skipped, so the answer is right. But node 3 was walked onto five times. Put many such diamonds in a row, and each one doubles the routes to the next. With 25,000 of them, the routes to the last node number 2 multiplied by itself 25,000 times.

Even one long chain is slow. With 100,000 nodes, there are about 5 billion walks to count.

Each step of a walk ends a different path, so the time is O(paths). The arrows and the counts take O(n + m) space, for `n` nodes and `m` arrows.

## Sort the nodes, then pass tallies along the arrows

Two routes that reach the same node go on in the same ways. So we don't need the routes themselves. We need only the most nodes of each color that any of them can bring.

Give each node a tally of 26 counts: for each color, the most nodes of that color on any path ending there. To fill it, take the larger count, color by color, from the nodes that point into it. Then add one for the node's own color.

That works only if those earlier nodes are finished. So take the nodes in an order where every arrow points forward. For each node, count the arrows coming in from nodes not yet taken. A node with a count of zero is free: take it, hand its tally along its arrows, and lower the counts it points at.

The picture below runs this on the last example, with only the three columns that matter. Watch node 3, where two routes meet.

<figure data-figure="take"></figure>

Node 3 keeps x = 2 from one route and y = 1 from the other. No single path needs to hold both. Each column is about its own best path, and y wins in the end.

An order where every arrow points forward is called a topological sort. Building it by taking free nodes is Kahn's algorithm.

### When there is a loop

Each node on a loop waits for the one before it, all the way round. None of them ever becomes free, and neither does any node the loop leads to. So if some nodes are never taken, there is a loop, and the answer is -1.

<figure data-figure="stuck"></figure>

### Why it works

A node is taken only after every node pointing into it has handed over its tally. Any path ending at this node came through one of those, or starts here. So its tally is already the best of all of them, and it never changes again.

### The traps

Keeping only the longest route at each node loses counts. On the last example, node 3 would keep the route with two x nodes and forget its y. That returns 2, and the answer is 3.

Reaching a node twice is not a loop. On `diamond`, two routes meet at node 3, and the answer is 2, not -1.

### Cost

Each node is taken once. Each arrow merges 26 counts once. That is O(26 × (n + m)) time. The tallies take 26 numbers for each node, and the arrows are stored once, so the space is O(26 × n + m).
