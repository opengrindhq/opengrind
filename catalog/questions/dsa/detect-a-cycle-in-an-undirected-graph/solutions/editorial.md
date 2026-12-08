## Walk each part and remember the parent

Walk through each connected part of the graph, starting from an unseen node. Keep a stack of nodes to visit, and mark a node as seen when you first find it. For each node, remember which node you came from, its parent.

When you look at a neighbour that is already seen, there are two cases. If it is the parent of the node you are at, that is just the edge you walked along, so skip it. If it is anything else, you have found a second route to a seen node. The walk path between the two nodes plus this edge is a loop, so the answer is true.

If no such edge turns up in any part, the graph is a forest and the answer is false. Each node and each edge is handled a constant number of times, so the time is `O(V + E)` and the space is `O(V)`.

## Walkthrough

Take the square in the third example: `adj` is `[[1, 3], [0, 2], [1, 3], [0, 2]]`. Start at node 0 and mark nodes 1 and 3 as seen, both with parent 0. Pop node 3. Its neighbour 0 is its parent, so skip it. Its neighbour 2 is new, so mark it with parent 3. Pop node 2. Its neighbour 1 is already seen, and 1 is not its parent 3. So there is a cycle, and the answer is true.
