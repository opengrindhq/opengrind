## Walk up from every node

Whether a node is good depends on every node above it, not only on its parent.

It is tempting to look at the parent alone: count a node when it is not smaller than its parent. The picture below tries that on the fourth example. Watch the 3, under the 2.

<figure data-figure="parent-only"></figure>

The 3 is not smaller than 2, so the shortcut counts it. But 4, at the root, is on its path too, and it is bigger.

So check the whole path. Walk the tree once and note each node's parent. Then, from every node, go up one parent at a time. A bigger value stops the walk, and the node is not good. A walk that gets past the root has met nothing bigger, so the node is good.

The picture below runs it on the same tree. Watch the row of comparisons grow.

<figure data-figure="walk-up"></figure>

This is correct, because every value on every path is checked until one settles it. But the walks repeat each other: 2 and 3 both climb to the same root.

Each walk can be as long as the node's depth, so the time is O(n × depth). A tree of 100,000 nodes can be a single chain. When its values rise from the root down, no walk stops early. That is about 5 billion comparisons, too slow. The parent links take O(n) space.

## Carry the largest value down

A node only has to pass one test: is anything above it bigger? If it is not smaller than the largest value above it, it is not smaller than any of them. So the largest value above a node is all it needs to know.

That number is easy to keep up to date on the way down. A child's path is its parent's path plus the parent. So the child's number is the larger of the parent's number and the parent's own value.

Walk the tree from the root and hand each child its number. A stack holds the nodes still waiting, each with its number. The picture below runs this on the same tree. Watch the number each child waits with: 6 replaces 4 for the 5, but 2 does not replace 4 for the 3.

<figure data-figure="carry"></figure>

This is a depth-first walk that carries a running maximum.

### Why it's correct

The root has nothing above it, so its number starts below every value. Each step down keeps the larger of two values. So every number is exactly the largest value on the path above its node, and one comparison decides the node.

Two slips break this:

- **Handing down the parent's own value** is the shortcut again. On `parent-trap`, `[5, 2, null, 3]`, it counts the 3 and returns 2. The answer is 1.
- **Starting the root's number at 0** rejects negative values that are good. On `negative-chain`, `[-3, null, -2, null, -1]`, it returns 0. The answer is 3.

An equal value above does not spoil a node, so the comparison is "at least", not "larger than". In the second example, `[7, 7, 7]`, all three nodes are good.

### Cost

Each node goes on the stack once and comes off once, with one comparison, so the time is O(n). The stack holds at most about one waiting node for each level, so the space is O(depth). On a single chain the depth is `n`, and an explicit stack avoids running out of recursion there.
