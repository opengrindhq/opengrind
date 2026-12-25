## Check each node's path back to node 0

A node that isn't blocked may still be out of reach. In the fourth example, nodes 6 and 7 are free to step on, but blocked node 2 stands between them and node 0.

In a tree there is exactly one path between node 0 and any other node. So a node can be reached exactly when no node on that path is blocked, the node itself included.

That gives a direct method. First find every node's parent, the next node on the way to node 0. Then climb from each node, parent by parent, and stop at a blocked node. Count the nodes whose climb gets to node 0.

The picture below climbs from each node of the fourth example in turn. In the list beside the tree, watch the same nodes come up again and again.

<figure data-figure="climb"></figure>

This is correct, but the climbs repeat each other's work. If the tree is one long chain of 100,000 nodes, they can add up to about five billion checks. That is O(n × depth) time, where depth is the longest path down from node 0, and O(n) space.

## Search outward from node 0

Turn it round and walk out from node 0. If we stand on a node we have reached, every clear neighbour can be reached too. We already know the path behind us is clear, so there is no need to climb it again.

A blocked node is simply never entered. Everything past it then drops out by itself, because the search has no other way in.

So keep a stack: a pile where the last node put on is the first one taken off. It holds the nodes we can reach but haven't counted. Take one, count it, and look at its neighbours. Put a neighbour on the stack if it is neither blocked nor seen before, and mark it as seen.

The picture below runs this on the same tree. Watch nodes 6 and 7: they turn grey the moment node 2 is left out, and the search never looks at them.

<figure data-figure="search"></figure>

This is a depth-first search. With a queue, which takes the oldest node first, it would be a breadth-first search. The count is the same.

### Why the count is right

Every node on the stack was reached by stepping from a counted node onto a clear one, so nothing out of reach is counted. And no reachable node is missed. Follow its clear path from node 0: each node on it puts the next one on the stack, unless that one is there already.

The seen mark matters even without cycles. Each edge can be walked both ways, so a child would put its parent back on the stack, and the search would never end.

Two mistakes are common:

- **Walking through a blocked node.** Leaving it out of the count is not enough. With the chain `0 - 1 - 2` and node 1 blocked, a search that passes through node 1 returns 2. The answer is 1.
- **Storing each edge one way.** An edge written `[2, 0]` also leads from 0 to 2. Add each node to the other's list of neighbours.

### Cost

Marking the blocked nodes and building the lists of neighbours takes O(n). Each node goes on the stack at most once, and each edge is looked at no more than twice, once from each end. A tree has `n - 1` edges, so the search is O(n) time. The lists, the marks and the stack take O(n) space.
