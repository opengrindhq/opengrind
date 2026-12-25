## Walk every subtree from scratch

Every node has its own subtree, so every node has a different average to check.

Take the rule at its word. At each node, walk its whole subtree, add up the values and count the nodes. Divide, round down, and compare the result with the node's value. Then do the same at the next node.

The picture below does this on the first example. Each row of the grid is one node's turn. Watch the columns for D, E and F fill up more than once.

<figure data-figure="each-subtree"></figure>

This is correct, because it follows the definition at every node. But each value is read again for every node above it. This tree has 6 nodes, and the grid holds 14 reads.

**Time** is O(n²) in the worst case, a chain. With 1,000 nodes that is about 500,000 reads, which still runs quickly. **Space** is O(h) for the open calls, where h is the height of the tree.

## One post-order pass

While adding up A's subtree, we also pass through all of B's and C's. The first method throws those smaller totals away. Keep them, and no value is read twice.

A subtree is a node plus its two children's subtrees. So its sum is the node's value plus the two sums below it. Its size, the number of nodes in it, is one plus the two sizes below it. If each child hands up its sum and its size, the parent can work out its own average at once.

A missing child hands up 0 and 0, because an empty subtree adds nothing.

The picture below runs this on the same tree. Watch the two numbers beside each node. Its parent reads those and looks no deeper.

<figure data-figure="hand-up"></figure>

Handling both children before their parent is called a post-order walk, a kind of depth-first search.

### Why it is correct

A leaf hands up its own value and 1, which is right. Every other node adds itself to two pairs that are already right, so its own pair is right too. Each node is checked once, against its true average.

A node that doesn't match still hands up its two numbers. Its parent needs them either way.

### Why not hand up the average?

One number looks simpler than two. The picture below tries it on the same tree. It goes well until the last step.

<figure data-figure="average-only"></figure>

An average forgets how many nodes it came from. So a child with a large subtree weighs the same as a single node. The sum and the size keep that count.

The other trap is the rounding. On `round-trap`, the tree `[5, 6]`, the root's average is 5.5. Rounded down, that is 5, and the root matches. Rounding to the nearest whole number gives 6 and misses it.

### Cost

**Time** is O(n). Each node is visited once, with constant work.

**Space** is O(h) for the open calls. That is O(n) on a chain and about log n on a balanced tree.
