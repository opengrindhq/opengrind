## Add up both sides at every node

A node's tilt compares two whole subtrees, not two children. The two values just below a node can be close while everything under them is far apart.

So take the rule at its word. At each node, walk the whole left subtree and add it up. Do the same on the right. The gap between the two sums is the tilt. Then move on to the next node.

The picture below does this on the fourth example. Watch the coloured nodes: the ones at the bottom are added up more than once.

<figure data-figure="both-sides"></figure>

This is correct, because it follows the definition at every node. But a value is added again for every node above it.

**Time** is O(n × h), where h is the height of the tree. A chain of 10,000 nodes makes about 50 million additions. On a balanced tree, h is only about log n.

**Space** is O(h), for the calls still open.

## Sums on the way back up

When we add up the root's left side, we also pass through every smaller subtree inside it. The first method throws those smaller sums away. Keep them, and nothing has to be added twice.

A subtree's sum is the node's own value plus the sums of its two children's subtrees. So if each child hands up its sum, the parent needs nothing else. Each call does two things, after both its children are done:

1. Add the gap between the two sums it was handed to a shared total.
2. Return its own subtree's sum to its parent.

A missing child returns 0, which is the sum of an empty side.

The picture below runs it on the same tree. Watch the number beside each node. Its parent reads that number and looks no deeper.

<figure data-figure="hand-up"></figure>

Handling both children before their parent is called a post-order walk, a kind of depth-first search.

### Why it is correct

A leaf's sum is its own value, which is right. Every other node adds its value to two sums that are already right, so its sum is right too. Each tilt therefore compares the true sums of both sides. Every node is visited once, so every tilt is counted once.

### The traps

The call returns one number and adds another to the total. Mixing them up is the usual mistake. On `only-root-counts`, the tree `[1, 2, 3, 4]`, the answer is 7. If each call returns the tilt instead of the sum, every leaf hands up 0, so the total comes out as 0 for every tree.

- Comparing the two children's values misses what lies below them. On `child-values-trap` that gives 15, not 19.
- Every node has a tilt. Working out only the root's gives 3 on `only-root-counts`, because node 2 has a tilt of 4.
- The total can pass 32 bits. A chain of 10,000 nodes, each holding 1000, gives 49,995,000,000.

### Cost

**Time** is O(n). Each node is visited once, with constant work.

**Space** is O(h) for the open calls. That is O(n) on a chain and about log n on a balanced tree.
