## Peel off nodes nothing waits on

Count the arrows pointing into each node. Put every node with a count of zero in a queue. Those nodes wait on nothing, so they can be finished first.

Take a node from the queue and remove its arrows. Each node it points to loses one waiting arrow. When a node's count reaches zero, nothing is left waiting on it, so it joins the queue. Keep going until the queue is empty.

Now compare how many nodes joined the queue with how many nodes the graph has. If every node joined, the graph has no cycle. If some did not, they are stuck. Each stuck node still has an arrow coming in from another stuck node. Walk backwards along those arrows, and you must eventually come back to a node you have already seen. That loop is a cycle, so the answer is true.

Each node joins the queue once and each arrow is used once, so the time is `O(V + E)` and the space is `O(V)`.

## Walkthrough

Take the third example, where `adj` is `[[1], [], [3], [2]]`. Node 0 has no arrows coming in, so its count is 0. Node 1 has a count of 1 from node 0, node 2 has a count of 1 from node 3, and node 3 has a count of 1 from node 2. Only node 0 starts in the queue. Finishing 0 lowers node 1 to zero, so 1 joins. Nodes 2 and 3 never reach zero, because each waits on the other. The queue holds 0 and 1, but the graph has 4 nodes, so the answer is true.
