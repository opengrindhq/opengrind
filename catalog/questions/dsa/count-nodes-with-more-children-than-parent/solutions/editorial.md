## Sweep the pairs until every node has a parent

Comparing two child counts is easy. But a pair such as `[5, 7]` doesn't say which end is the parent, so we can't count any children yet.

We do know one thing: node `0` is the root. So if a pair holds node `0`, the other end is its child. The same works one level down. Once a node is connected to the root, any pair that joins it to an unplaced node makes it that node's parent.

So read all the pairs, and use each one that has exactly one placed end. Then read them all again, until a sweep places nothing new. The picture below runs this on the fourth example. Watch the last two sweeps. Each reads every pair again, to place one node and then none.

<figure data-figure="sweeps"></figure>

With every parent known, two short passes finish the job. In the first, each node except the root adds 1 to its parent's child count. In the second, we compare each node's count with its parent's.

This is correct, but it reads the same pairs many times. Take a chain of 5,000 nodes whose pairs are listed from the far end. Each sweep places one node, so that is about 25 million reads. The time is O(n²) in the worst case, and the space is O(n).

## Breadth-first from the root

A pair is useful only when one of its ends has just been placed. So when we place a node, we should go straight to its own pairs instead of reading the whole list.

To do that, first give each node a list of its neighbours. Each pair adds one entry at both ends. Then start at the root and walk outward. When we step from a node to a neighbour we haven't reached, the node we came from is the parent.

The picture below walks the fourth example. Each node takes one turn, in the order the nodes were reached. Watch the crossed-out neighbour: that is the parent, which we must not step back to.

<figure data-figure="outward"></figure>

Taking nodes in the order they were reached is called breadth-first search. The nodes waiting for a turn form a queue, a line where the first to join is the first to leave.

Now count the children and compare. In the picture below, every node shows its child count.

<figure data-figure="compare"></figure>

### Why it's correct

In a tree there is only one path from the root to any node. The walk follows that path, so the node it comes from is the next one up, which is the parent. Every parent is known before any counting starts, and every count is finished before any comparison.

Trusting the order inside a pair breaks this. In the test `parent-second`, the pair `[1, 0]` lists the child first. Reading it as "1 is the parent of 0" gives 0, but the answer is 1.

### Cost

Each node takes one turn, and each pair is looked at twice, once from each end. The counting and comparing passes are one step per node. That is O(n) time. The neighbour lists, parents and child counts take O(n) space.
