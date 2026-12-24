## Peel off nodes nothing waits on

One arrow tells you nothing about a cycle. You only see it after following several arrows and coming back, and you don't know where to start.

The simplest check tries every start. From each node, follow the arrows everywhere they lead, and see whether you return to that node. This is correct, because every node on a cycle can reach itself. But each search may walk the whole graph again. With V nodes and E arrows that is O(V × (V + E)) time, up to 200 million steps at the largest size.

### A shortcut that fails

It is tempting to walk the graph once and call any second arrival a cycle. The picture below tries that on the second example.

<figure data-figure="seen-before"></figure>

Two routes from node 0 meet at node 3. The second arrival is real, but nothing leads back. So seeing a node twice is not enough.

### Finish the nodes that can't be on a cycle

Turn the question round, and look for nodes that are surely not on a cycle. A node with no arrow leading into it is one: no walk can come back to it.

So finish that node and cross off its arrows. No cycle passes through it, so no cycle uses those arrows. Now another node may have no arrow leading into it, and the same reason holds for that one.

We never need to search for the next free node. Count the arrows into each node, and lower a count when an arrow is crossed off. A node whose count reaches zero joins a queue, a line where the first in is the first out.

The picture below runs this on the fourth example. Watch node 2, which needs both of its arrows gone, and node 3, which never gets to zero.

<figure data-figure="finish"></figure>

Three of the seven nodes are finished, so the answer is true. The next picture takes the same steps on the second example, where the shortcut went wrong. Node 3 waits for both routes, then gets finished like the rest.

<figure data-figure="all-finished"></figure>

### Why the count is enough

A node on a cycle is never finished. The node before it on the cycle would have to be finished first, and the one before that, all the way round.

If any nodes are left over, each has an arrow in from another left-over node, or from itself. Walk back along those arrows. There are only so many nodes, so you must reach one twice, and that is a cycle.

Not every left-over node is on the cycle. In the fourth example node 6 only hangs off it. That doesn't matter, because we return true or false.

This is Kahn's algorithm, the usual way to build a topological sort: an order where every arrow points forward. A graph has such an order exactly when it has no cycle.

### The traps

Put every node with a count of zero in the queue at the start, not only node 0. On `adj = [[], [2], []]`, starting from node 0 alone leaves nodes 1 and 2 unfinished. That returns true, but the answer is false.

An arrow from a node to itself counts too. On `adj = [[0]]`, node 0 has a count of 1 and never becomes free, so the answer is true.

### Cost

Each node joins the queue at most once, and each arrow is crossed off at most once. That is O(V + E) time. The counts and the queue hold one entry for each node, so it is O(V) space.
