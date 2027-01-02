## Keep one height per node

One missing child deep in the tree spoils every subtree above it. So we can't tell whether a subtree is perfect by looking only at its top.

### The slow way first

Take each node in turn and walk its whole subtree. Check that every node above the leaves has two children and that all the leaves are equally deep. If so, write down the size. At the end, sort the sizes and take the `k`-th.

This is correct, but a node is read once for itself and once more for every node above it. In a chain of 2,000 nodes, that is about 2 million reads. That is small enough to finish here, but almost all of it is repeated work.

### What a parent needs from its children

A parent doesn't need to look at its whole subtree again. It needs one number from each child: the height, which is the number of links down to the deepest leaf. If the child's subtree is not perfect, that number is -1.

The picture below shows the rule on four small trees. Watch what the top node gets in each.

<figure data-figure="rule"></figure>

So a node with two children is perfect when both heights are equal and neither is -1. Its own height is then one more.

### Children before their parent

Each node needs its children's heights first. Start a list with the root. Read it from the front, and add each node's children at the end. A node joins the list only when its parent is read, so every parent comes before its children. Going level by level like this is called breadth-first order.

Now read that list backwards, and children come before their parent. The picture below does this on the first example. Watch node 2 and node 4 use the heights already written.

<figure data-figure="walk"></figure>

The height gives the size too. Each level of a perfect tree has twice as many nodes as the level above. So a height of `h` means `2^(h + 1) - 1` nodes: 1, 3, 7, 15 and so on.

### Why it is correct

A leaf gets height 0, which is right. Every other node decides from heights that are already right, and the rule covers every case. So each perfect subtree adds its size exactly once, and no other subtree adds one.

If the list of sizes has fewer than `k` entries, the answer is -1. In the second example only the two leaves are perfect, and `k` is 3.

That example also catches a smaller slip. Both of the root's children have -1 there. Those heights are equal, so a check for equal heights alone would call the root perfect.

### Why not compare sizes?

It is tempting to keep each subtree's size and call a node perfect when its two children have equal sizes. The picture below tries it on another small tree.

<figure data-figure="equal-sizes"></figure>

Equal sizes don't mean equal shapes. The height marked -1 carries the fault up. A size doesn't.

### Cost

**Time** is O(n log n) for `n` nodes. Each node is listed once and decided once, with constant work, so the walk is O(n). Sorting up to `n` sizes takes the rest.

**Space** is O(n), for the list, the heights and the sizes. Nothing here is recursive, so a chain of 2,000 nodes can't overflow the call stack.
