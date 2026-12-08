## Keep a queue of free nodes

A node with no unplaced node pointing into it is always safe to place next. Count the arrows into each node. Every node with a count of zero can go first, so put those in a queue.

Take a node from the queue and add it to the answer. For each node it points to, lower that node's count by one. When a count reaches zero, that node is free, so add it to the queue. Each arrow is handled once, so the time is `O(V + E)` and the space is `O(V)`.

## Walkthrough

Take the first example. Node 4 points to 0, node 0 points to 1 and 2, and nodes 1 and 2 both point to 3. The arrow counts are: node 0 has 1, nodes 1 and 2 have 1 each, node 3 has 2, and node 4 has 0. Only node 4 starts in the queue. Placing 4 drops node 0 to zero, so it joins. Placing 0 frees nodes 1 and 2. Placing 1 and then 2 drops node 3 to zero, so it goes last. The answer is 4, 0, 1, 2, 3.
