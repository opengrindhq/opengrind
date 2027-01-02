## Add up both sides of every node

Each node needs two numbers that aren't written anywhere: the sum of its left side and the sum of its right side.

Take the rule at its word. At each node, walk everything on the left and add it up. Do the same on the right. The node passes when both sums equal its value. An empty side sums to 0.

The picture below does this on the fourth example. Each row of the grid is one node's turn. Watch columns D, E and F: each of them is read for more than one node.

<figure data-figure="each-side"></figure>

This is correct, because it follows the rule at every node. But it adds up the same values again and again. To test A, it sums B's whole subtree. To test B, it starts over on D and E.

**Time** is O(n²) in the worst case, a chain. There, each node reads every node below it, so 100,000 nodes need about 5 billion reads. **Space** is O(h) for the nodes waiting to be visited, where h is the height of the tree.

## Sums from the bottom up

A subtree is one node plus its two sides. So its sum is the left sum, plus the right sum, plus the node's own value. If both children already know their subtree sums, the parent can test itself with two reads.

So every child must be done before its parent. We get that order in two passes.

The first pass lists every parent before its children. Start with the root. Take a waiting node, put it on the list, and let its children wait. The waiting nodes are kept in a stack, a pile where the last one added is the first one out.

<figure data-figure="parents-first"></figure>

Read backwards, that list puts every child before its parent. Here that gives D, E, B, F, C, A: for every node, its left side first, then its right side, then the node itself. That order is called post-order.

The second pass goes backwards and stores a sum for each node. Watch the sum in each box in the picture below. The node's parent reads that sum and looks no deeper.

<figure data-figure="store-sums"></figure>

### Why it is correct

A leaf has two empty sides, so its stored sum is its own value. Every other node adds its value to two stored sums that are already right, so its own sum is right too. Each node is then tested once, against its true side sums.

### Three easy mistakes

- **Comparing with the children's values.** A side is everything on that side, not only the child. In `zero-sum-sides` the root holds 0 and its children hold 1 and 2. Both sides still sum to 0, so the root passes.
- **Skipping leaves.** A leaf that holds 0 passes. In `zero-five` all five nodes pass, and three of them are leaves.
- **Storing a sum only for nodes that pass.** In `example-4`, C fails, but A still needs C's sum.

### Cost

**Time** is O(n). Each node is listed once and tested once, with constant work each time.

**Space** is O(n), for the list and the stored sums.

A recursive function can do the same in one pass: it returns each subtree's sum to its caller. Its open calls take O(h) space. On a chain of 100,000 nodes, though, that many open calls can overflow the call stack. The version here avoids that.
