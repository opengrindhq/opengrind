## One report from each node

One water node at the very bottom spoils every subtree that contains it. So a node can't tell from its own value whether it is the top of an island.

### Read every subtree

The simplest way is to take each node as the top and read everything below it. If every node is land, its count is a candidate. Keep the largest.

This is correct, because every subtree gets its own look. But it reads the same nodes again and again. In the first example, a node on the bottom row is read three times: for the root, for its parent and for itself. On a chain of n land nodes the reads add up to about n²/2. For 50,000 nodes that is more than a billion.

### Counting land is not enough

A tempting shortcut is to count the land in each subtree and not worry about water. The picture below runs it on `count-land-trap`. Watch the first step, at A.

<figure data-figure="count-land"></figure>

It returns 6, but the answer is 3. Water doesn't just leave a hole in the count. It means the whole subtree is no island. A needs to hear that there is water below.

### One number can say both

A parent needs two facts about each side: is there water in it, and if not, how many nodes does it have? One number carries both. So each node sends one report up to its parent:

1. If the node is land and neither side reported `-1`, it reports left + right + 1, its island's size.
2. Otherwise it reports `-1`, which means there is water here.

A side with no child is empty, and it reports 0. It adds no nodes, and it has no water.

The picture below runs this on the first example. Watch what B does with the two reports it gets.

<figure data-figure="reports"></figure>

Each parent uses its children's reports and never reads below them. So each node is visited once, not once for every node above it.

Settling both children before their parent is called post-order. The function calls itself on the left, then on the right, and only then decides.

### Why it is correct

A subtree is an island exactly when its top is land and neither side holds water. That is what the rule tests. So by the time a node decides, the reports below it are right, and its own is right too.

A `-1` climbs all the way to the root, because every node above the water has that water in its subtree. The best size is kept apart from the reports, so an island found low down is not lost. Every node is the top of one subtree, so every island is compared.

### The traps

- **Reporting 0 for water.** It looks like an empty side, so the parent still counts itself. The first example then returns 6, not 3.
- **Skipping the right side once the left reports `-1`.** The parent is ruled out, but islands on the right are not. The first example then returns 1, because C is never visited.

### Cost

**Time** is O(n). Each of the n nodes is visited once, with a few comparisons and one sum.

**Space** is O(h), where h is the tree's height: one open call for each level on the way down. On a chain, h is n.
