## Visit every node

Counting nodes is easy: visit them all. Each node asks its two sides how many nodes they hold, then adds one for itself. An empty side counts as 0.

The picture below runs this on a tree of twelve nodes. Watch the sizes grow from the bottom up.

<figure data-figure="every-node"></figure>

This is correct for any binary tree. But it uses nothing we were told about this one. It takes O(n) time, since every node is visited once. The recursion goes as deep as the tree, so it takes O(h) space, where h is the number of levels.

The question asks for less work than that. We need a way to count nodes without visiting them.

## Compare the two outer paths

A full tree needs no visits. Each level holds twice as many nodes as the one above, so h full levels hold 1 + 2 + 4 + ... = 2^h − 1 nodes.

How many levels are there? Follow left children from the root. The last level fills from the left, so this path always reaches it. The picture below shows what goes wrong if we stop there.

<figure data-figure="left-path-only"></figure>

The left path can't see a gap in the last level. The right path can. If following right children gives a path just as long, the last level reaches its right end. It fills from the left, so it has no gap, and the formula is exact.

If the right path is shorter, the formula would count too many. Then count the root as one node, and test each of its two sides the same way. The picture below runs this on the twelve-node tree. Watch the grey nodes: they are counted, but no path touches them.

<figure data-figure="outer-paths"></figure>

### Why it stays fast

It looks as if both sides could split again and again. They can't. The last level fills from the left, so it runs out at one point. The side that point is not in has no gap.

So at least one side of every node is full, and that side ends after two short walks. Only the other side can split again. In the picture, node 2's side ends at once, and only node 9's side goes on.

Both sides must still be counted. On `left-heavy-twelve`, counting only the left one gives 1 + 7 = 8, but the answer is 12.

### Cost

A complete tree of n nodes has about log n levels. At most two subtrees are tested on each level, and each test walks two paths of at most log n nodes. That is O(log² n) time.

A tree of 50,000 nodes has 16 levels, so no test takes more than 32 steps. The recursion is at most one call per level deep, so it takes O(log n) space.
