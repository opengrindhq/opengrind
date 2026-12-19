## Collect every value and sort

The values are spread over the tree, but `k` counts them in sorted order. The tree's shape doesn't look like a sorted list.

The simplest way is to make that list. Visit every node, write its value down, sort what you wrote, and take the `k`-th item. A stack of nodes still to visit is enough to reach them all.

The picture below walks the first example. Watch the list of values: it comes out in the order of the tree's shape, so nothing can be ruled out until every node is in.

<figure data-figure="collect-all"></figure>

It is correct, because every value is written down before the sort. But it always visits all `n` nodes and sorts them, even when `k` is 1. That is O(n log n) time and O(n) space. The tree already keeps its values in order, and this throws that order away.

## Walk in order and stop at k

Look at any node. Every value in its left side is smaller, and every value in its right side is larger. So in sorted order the node comes right after its whole left side, and right before its whole right side.

That gives a walk that meets the values smallest first. At each node, walk its left side first, then count the node, then walk its right side. Visiting each node between its two sides like this is called an in-order walk. The `k`-th node it counts is the answer, and the walk can stop there.

To walk a left side and come back, keep a pile of nodes still waiting to be counted, the last one added on top. From the current node, go left as far as you can, putting each node on the pile. The node on top then has no left side, and every node under it is larger. So it is the next smallest: count it, then start again from its right child.

The picture below runs this on the first example. Watch the row of values counted: it fills in sorted order, one per step, and the walk stops when the count reaches `k`.

<figure data-figure="walk-in-order"></figure>

In the first example, 8, 9 and 10 are never visited. Everything after the answer in sorted order can be left alone.

### Why nothing is missed

A node is counted only once its whole left side is counted. Every node still on the pile sits above it, and the node is in that node's left side, so the one on the pile is larger. Its own right side, and everything not reached yet, is larger too. So each count is the next smallest value, and the `k`-th count is the `k`-th smallest.

Two near-misses break this. Visiting the node before its left side, a pre-order walk, gives 2, 1, 3 on the tree in `preorder-trap`, so it returns 1 for `k = 2` where the answer is 2. And a version that uses the size of the left side must lower `k` by the values it passes when it goes right. Keeping `k` unchanged finds nothing on `offset-trap`.

### Cost

Every node goes on the pile at most once and comes off at most once. The ones that come off are the `k` counted. The ones still on the pile at the end lie on one path down the tree, at most `h` of them, where `h` is the height. So the time is O(h + k). The pile holds one path down the tree at most, so the space is O(h). On a tree that is a straight line, `h` is `n`.
