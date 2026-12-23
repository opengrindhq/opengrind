## Bottom-up heights

A tree can look even at the top and still lean badly further down. So the rule has to be checked at every node, not only at the root.

The picture below runs the root-only check on `root-only-trap`. Watch the last step: both sides of the root are equally high, but the two nodes under it each lean to the left.

<figure data-figure="root-only"></figure>

It returns `true`, but the answer is `false`.

### Measuring again and again

We could repeat that check at every node: measure both sides, compare, then move down to the children. It gives the right answer, but it repeats work. Measuring the root's sides walks the whole tree. Measuring its children's sides walks most of it again. A node deep in the tree is counted again for every node above it.

### Let each node pass up its height

Take one node. The longest chain down from it goes through its taller side, or either side when they tie. So its height is one more than the taller side's height, and an empty side counts as 0. If the children already know their heights, no counting is left to do.

So visit children before their parent. Each node does two things:

1. Compare the heights of its two sides. If the gap is more than one, the answer is `false`.
2. Otherwise, keep its own height for its parent to use.

The picture below runs this on the first example. The blue nodes are the children whose heights are being used. Watch node 2: it uses the two heights under it and never looks further down.

<figure data-figure="heights"></figure>

Visiting children before their parent is called post-order. The Python code gets this order with a loop. It lists each node before its children, then goes through that list backwards.

The C++, Java and JavaScript code uses recursion. Each call returns its node's height, or `-1` when something below is out of balance. No real height is negative, so `-1` is a safe signal.

### Why it is correct

Each height is right because the heights under it were worked out first. Every node's gap is checked, so a `true` means the rule holds everywhere.

A `false` can come early. The picture below runs the same code on the tree that fooled the root-only check. Watch node 5, where the walk stops.

<figure data-figure="first-failure"></figure>

### The trap

The limit is one, not two. On `step-two-trap`, the root has a chain of two nodes on one side and nothing on the other. The gap is 2, so the answer is `false`. Code that allows a gap of two returns `true`.

### Cost

**Time** is O(n), because each node is checked at most once, with constant work.

**Space** is O(n). The Python code keeps a list of the nodes and their heights. The recursive code keeps one open call for each level of the current branch. That is O(h), where h is the tree's height, and on a chain h is n.
