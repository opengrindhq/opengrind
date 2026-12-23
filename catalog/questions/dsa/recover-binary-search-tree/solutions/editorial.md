## Try every pair of nodes

Two values are in the wrong places, but nothing in the tree marks them.

The simplest way is to try every pair. Swap the values of two nodes, then check the whole tree.

One reading does the check. At each node, read its left side first, then the node, then its right side. This is called reading in order. In a search tree the values then only rise.

The picture below tries pairs on the third example. Watch the row: a red value is smaller than the one before it, so that pair is wrong and is swapped back.

<figure data-figure="every-pair"></figure>

Only one swap makes all the values rise, so the first pair that works is the answer. But there are about n²/2 pairs, and each check reads all n nodes. That is O(n³) time, too slow for 1,000 nodes. The lists take O(n) space.

## Collect the nodes in order, then fix the breaks

Read the damaged tree in order once, and look at where the values fall. Call each fall a break: a value larger than the one right after it.

The swap put a large value too early and a small value too late. The large one is taller than what follows it: the first break. The small one is lower than what comes before it: the last break.

`first` is the earlier node of the first break. `second` is the later node of the last break. Swap their values.

The picture below runs this on the first example. Watch the columns: they fall twice, and each fall names one wrong node.

<figure data-figure="two-breaks"></figure>

When the two values are next to each other in order, there is only one fall, and it names both. The picture below shows it on the third example.

<figure data-figure="one-break"></figure>

This is why `second` is set at the first break too, and only moved if another break comes. Code that waits for two breaks swaps nothing on `adjacent-swap`.

### Why the two breaks are enough

Every other value is in its right place, so any two neighbours among them rise. Only a pair that holds a wrong value can fall. The large value is bigger than everything between the two places, and the small value is smaller. So the falls are exactly the two we described, or one when nothing is between them.

The near-miss swaps the two neighbours at the first break. On `far-leaves` that trades 7 with 2, but the values to trade are 7 and 1.

### Cost

Each node is read once and compared once, so the time is O(n). The list of nodes takes O(n) space.

## Walk in order with temporary links

The list is not really needed. Each comparison uses only the node visited just before, so one variable, `previous`, can replace it.

What still takes memory is the walk. After a left side is done, we must climb back to the node above it. A stack remembers the way, and on a chain of left children it holds all n nodes.

The tree has room for that. The last node of a left side has no right child, so its right pointer is free. Before going left, point it back at the node we are leaving. When the walk comes back by that link, the left side is done: remove the link, visit the node, and go right. Walking this way is called a Morris walk.

The picture below runs it on the first example. Watch the links in orange: each is laid before a left side is walked, and is gone after it.

<figure data-figure="links"></figure>

The nodes come in the same order as in the list, so the same rule finds `first` and `second`.

### Why the tree keeps its shape

A link is laid only when the walk goes into a left side, and the walk leaves that side only by the link. So every link is met again and removed. Stopping early at the second break would leave links behind, with a cycle in the tree. That is why the swap waits until the walk ends.

### Cost

A node with a left side is worked on twice, any other node once. Finding the last node of each left side follows each right pointer at most twice in total. So the time is O(n). The walk keeps a few pointers, so the extra space is O(1).
