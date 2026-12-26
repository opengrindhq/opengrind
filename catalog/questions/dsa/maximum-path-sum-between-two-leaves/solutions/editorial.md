## Try every pair of leaves

Any two leaves are joined by exactly one path. The hard part is that you don't know which two leaves to take, or where their path turns.

The simplest way is to try them all. Walk the tree once and keep each leaf's root path: the nodes from the root down to that leaf. For two leaves, the root paths start out the same and then split. The last node they share is the highest node on the path between the leaves. Add that node once, then the rest of both root paths.

The picture below does this for the third example. Watch how often the same nodes are added again.

<figure data-figure="every-pair"></figure>

This is correct, but slow. With n nodes there can be about n²/8 pairs of leaves, and one path can hold up to n nodes. That is O(n³) time at worst. The root paths take O(n²) space. At 500 nodes it still finishes in time.

## One walk, children first

Don't pick the leaves. Pick the highest node.

Every path between two leaves has exactly one highest node. The path climbs to it from one leaf and goes down to the other. At every other node on the way, the path uses only one child.

<figure data-figure="highest-node"></figure>

So fix a node on top. The largest path there is the node itself, plus the largest sum going down its left side, plus the largest going down its right. Those side sums don't depend on each other. And each node can work out its own largest sum from what its children hand up, so nothing is added twice. Handling children before their parent is called a post-order walk.

The picture below runs it on the third example. Each node does two separate things:

- **It tries itself on top.** With two children, it adds both sides and its own value, and keeps the best total.
- **It hands up one side.** Its parent gets its value plus the larger side, because a path that goes on up can't use both.

<figure data-figure="one-walk"></figure>

**Why nothing is missed.** Take any path between two leaves. When its highest node was on top, each side was as large as it could be. So the total tried there is at least this path's total. Every total tried is also a real path, so the best one is the answer.

A node with one child can't be the highest node, because the path would have only one leaf. It hands up its sum and leaves the best alone. A tie between two sides changes nothing: either one gives the same sum.

### The traps

The first is trying only the root on top. The picture below runs that on `answer-avoids-root`.

<figure data-figure="only-the-root"></figure>

The second is starting the best at 0. A tree with one leaf has no path at all, and must give −1. The picture below runs `one-leaf-chain`.

<figure data-figure="no-second-leaf"></figure>

Zero can also be a real answer: in `all-zeros`, every path totals 0. Starting at −1 keeps the two apart, because no real total is negative.

The third is handing up both sides. On `example-3`, node 7 would hand up 1 + 7 + 9 = 17, and the root would return 27, not 26. That "path" forks at node 7 and has three ends.

### Cost

Each node is handled once, with a few additions, so the time is O(n). The recursion goes as deep as the tree, so the space is O(h), where h is the height. In a tree that is one long line, h is n.
