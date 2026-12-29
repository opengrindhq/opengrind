## Collect every leaf

Going left from the root sounds like enough, but the left side can turn right further down. The node where the left children run out may not be a leaf at all.

So start with a way that can't miss it. Visit every node, and at each one finish the left side before the right side. Write down each node that has no children. The leaves are written from left to right, so the first one written is the answer.

The picture below runs this on the fourth example. Watch when 7 is written, and how much is visited after that.

<figure data-figure="every-leaf"></figure>

It is correct, but it always visits all `n` nodes, so it takes O(n) time. The list of leaves and the chain of open calls take up to O(n) space. The answer was known at the first leaf, and the rest of the walk was wasted.

## Stop at the first leaf

Now stop as soon as a leaf turns up. A stack makes that easy: a pile of nodes still to visit, where the one put on last is taken first.

Take the top node. If it has no children, return its value. Otherwise push its right child, then its left child. The left child is on top, so the left side is always taken first.

Watch the orange nodes in the picture below.

<figure data-figure="stack-walk"></figure>

The walk stops at 7, the fourth node taken. The nodes 8 and 4 were waiting on the stack, and nobody ever came back for them.

This is no accident. We step into a side only when it has a node, and every such side ends in a leaf. So the walk finds its leaf without ever turning back. It takes one node on each level, which is O(h) time for a tree of height `h`. The stack keeps at most one waiting node for each level, so it is O(h) space.

## Walk down without turning back

If the waiting nodes are never taken, we don't need to keep them. That leaves one node to remember: the one we are on.

At each node there are three cases:

- It has a left child. That side holds a leaf, and all its leaves come before those on the right. Go left, and forget the right side.
- It has only a right child. Every leaf below is on that side. Go right.
- It has no children. It is the leaf we want.

The picture below walks the same tree. Each step to the left crosses out the right side beside it.

<figure data-figure="walk-down"></figure>

### Why it's correct

The leftmost leaf is always under the node we are on. That is true at the root. A step left keeps it true, because a left side that isn't empty always has a leaf. A step right keeps it true, because there was nothing on the left. So when the walk stands on a leaf, that leaf is the answer.

The usual slip is to stop when there is no left child. On the tree `[1, null, 2]` that returns 1. But 1 has a right child, so it isn't a leaf, and the answer is 2.

### Cost

Each step goes down one level, so the time is O(h). When the tree is one long chain, `h` is `n` and every node is visited. Only the current node is stored, so the space is O(1).
