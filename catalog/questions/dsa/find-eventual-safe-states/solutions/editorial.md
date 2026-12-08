## Search from each node for a loop

For each node, search every route out of it. Keep the nodes on the current route. If a route comes back to one of them, a loop can be reached, so the node is not safe. If every route ends, the node is safe.

This is correct, and it is short to write. But the same nodes are searched again for every start. On a long line of 10,000 nodes, each search walks to the end, which is about 5 × 10⁷ steps in all, and a 10,000-node loop costs about the same. That is too slow for the time limit, so it is only a first step.

## Settle nodes backwards from the dead ends

A node is safe exactly when every arrow out of it leads to a safe node. So work from the other end. Nodes with no arrows out are safe at once. For each node, count how many of its arrows still lead to nodes that are not yet known to be safe.

When a node becomes safe, go to every node that has an arrow into it and reduce its count by one. Any node whose count reaches zero has only safe targets, so it is safe too and joins the queue. A loop never settles, because each node in it waits on another node in the loop. Nodes still unsettled at the end are not safe.

Walk through the graph `[[0, 2], [2], [3], [], [1]]`. Node 3 has no arrows out, so it is safe. Its arrow comes from node 2, whose count drops to zero, so 2 is safe. Node 2 is pointed at by 0 and 1. Node 0's count drops to 1, because its arrow to itself never clears, and node 1's count drops to zero, so 1 is safe. Node 1 is pointed at by 4, which becomes safe. The result is 1, 2, 3 and 4, sorted.

Each arrow is looked at once when its target settles, and each node is queued once, so the time is O(n + m). The space is O(n + m), for the lists of arrows in both directions.
