## Walk up from every node

Every deletion moves a whole branch up. Several can sit on one path, and the longest path before may not be the longest after. Rebuilding the tree after each deletion would be a lot of work.

So look at one path instead. The picture below follows the path to node 7, before and after the deletions of the fourth example.

<figure data-figure="moved-up"></figure>

A deletion takes one node out of a path and leaves the others in order. So a node's new level is the number of nodes still there on its old path to the root. The height is the largest such count.

That gives a simple method. From each node that is left, climb to the root and count the nodes that are not deleted. Watch the green nodes below. Watch, too, how often the same nodes are climbed.

<figure data-figure="climbs"></figure>

It is correct, because every node that is left gets its true level. But a climb can be as long as the tree is tall. In a chain of 100,000 nodes with 40,000 deleted, the climbs take about 3 billion steps. That is O(n × height) time. The marks for deleted nodes take O(n) space.

## Carry the count down from the root

Two children of the same node share their whole path above. So a node's count needs only its parent's count: add one if the node is still there, and nothing if it is deleted.

So start at the root with count 1 and hand counts down. The input gives parents, so first build a list of children for each node. Then keep a stack of nodes that wait, each with its count.

In the picture below, watch what a deleted node does. It adds nothing, so it hands its parent's count on to its own children.

<figure data-figure="hand-down"></figure>

This is a depth-first search that carries a count. Node 7 ends with 3, one more than node 6 or node 3, though all three started on the same level.

### Why it's correct

The root's count is right. If a parent's count is right, so is the child's, because the two paths differ only by the child. So every count is right, all the way down.

A deleted node's count can be compared with the best too. It equals the count of its nearest ancestor that is left, so it never raises the answer.

### Where near-misses go wrong

- **Subtracting the number of deleted nodes from the old height.** In the fourth example that gives 4 - 3 = 1, but the answer is 3. A deleted node shortens only the paths it lies on.
- **Stopping at a deleted node.** Its children are still in the tree. On the second example, stopping at node 1 returns 1 instead of 3.
- **Going through the labels in order.** A parent can have a larger label than its child, so its count may not be ready yet. Going down from the root always has it ready.

### Cost

Each node goes on the stack once and comes off once, so this is O(n) time. The marks, the lists of children and the stack hold at most one entry for each node, so it is O(n) space.

The stack is our own list, not function calls. A chain of 100,000 nodes would need 100,000 nested calls, which can crash a recursive version.
