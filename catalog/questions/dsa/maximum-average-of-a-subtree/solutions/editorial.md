## Add up every subtree from scratch

Each node is the top of its own subtree, so a tree with `n` nodes has `n` averages to compare. We can't tell from one value which average wins. In the fourth example the largest value is 20, but the answer is 8.

The simplest way follows the definition. Take each node in turn as the top. Walk everything below it, add up the values, count the nodes and divide. Keep the largest average.

The picture below does this on the fourth example. Each row of the grid is one top's turn. Watch the columns for D, E and F fill up more than once.

<figure data-figure="each-subtree"></figure>

This is correct, because it tries every subtree. But a value is read once for its own node and once more for every node above it. This tree has 6 nodes, and the grid holds 14 reads.

**Time** is O(n²) in the worst case, a chain. A chain of 100,000 nodes takes about 5 billion reads, which is far too slow. **Space** is O(n), for the nodes waiting to be visited.

## Totals and counts in one bottom-up pass

While adding up A's subtree, we also read all of B's and all of C's. The first method throws those smaller totals away. If we keep them, no subtree is added up twice.

A subtree is a node plus the subtrees of its children. So its total is the node's value plus the children's totals. Its count is one plus the children's counts.

That only works if the children are finished before their parent. Walking down from the root gives the opposite order, and that order is easy to get. Keep the waiting nodes on a stack, a pile where the last one added comes off first. Take a node off, write it down, and add its children.

<figure data-figure="parents-first"></figure>

A node starts waiting only after its parent is written, so every parent comes before its children. Read the order backwards, and every child comes before its parent. Handling children before their parent is called post-order.

Now take the nodes in that backwards order. The picture below keeps two numbers beside each node: its subtree's total over its count. Watch each parent read only the pairs its children kept.

<figure data-figure="keep-totals"></figure>

### Why it is correct

A node with no children keeps its own value and a count of 1, which is right. Every other node adds itself to pairs that are already right, so its own pair is right too. Every subtree is averaged once, so the largest can't be missed.

A single node counts as a subtree. In `leaf-beats-root`, the tree is a 1 with a right child 9. Skipping lone nodes gives 5, but the answer is 9.

### Why not keep only the average?

One number looks simpler than two. The picture below tries it on the same tree. It goes well until the last step.

<figure data-figure="average-only"></figure>

An average doesn't say how many nodes it came from. So a child's whole subtree weighs the same as a single node. The total and the count keep that size.

### Cost

**Time** is O(n). Each node is written down once and handled once, with constant work each time.

**Space** is O(n), for the order and for each node's total and count. The stack is our own, so a chain of 100,000 nodes can't overflow the call stack, as a recursive walk might.
