## Recursive walk

You reach the root first, but you can't record it yet. Its whole left subtree has to come before it. So the walk goes down, and later has to find its way back up.

Recursion makes that easy. Visit the left child, record the node, then visit the right child. The picture below runs it on the fourth example. Watch the orange nodes: each is a call that has started and is waiting for its left side.

<figure data-figure="calls-wait"></figure>

The order is right, and it takes O(n) time. But this answer breaks the memory rule. The open calls form a path down from the root, so they use O(h) space, where h is the height of the tree. On one long chain, that is every node. A stack of our own would hold the same nodes.

What the calls really remember is small: for each finished left side, which node to go back to. We need another place to keep that.

## Temporary links

The tree already has an empty place, and it is exactly where we need it.

Take node 5 in the fourth example. Which node is recorded just before it? The last one on its left side. A node's right side is recorded after the node, so the last one is as far right as you can go. That is node 4, and it has no right child. The picture below finds it, then puts its empty right link to use. Each node is drawn with a small box beside it: its right link.

<figure data-figure="free-link"></figure>

So at each node, called `cur`, there are three cases:

1. **No left child.** Nothing comes before it. Record it and go right.
2. **A left child, first visit.** Find the rightmost node of the left subtree, called `pred`. Point its right link at `cur`, then go left.
3. **A left child, second visit.** The search for `pred` finds a right link that already leads to `cur`. So the left side is done. Remove the link, record `cur` and go right.

The picture below runs this on the same tree. The orange nodes are waiting, as before, but now an arrow leads back up to each one.

<figure data-figure="links"></figure>

Going right is one move in the code, whether the right link leads down to a child or back up to a waiting node. This walk is called a Morris traversal.

### Why it's correct

A link into `cur` leaves from the last node recorded on its left side. So the walk comes back to `cur` when that side is done, and not before. Its right side is entered only after `cur` is recorded. Every node lands between its two sides.

The walk leaves a left side only by its link, and that link is removed on arrival. So when the walk ends, no link is left and the tree is as it was.

### The traps

Record `cur` on the second visit, not the first. Recording it as the link is laid gives preorder. On the tree `[2, 1, 3]` that gives 2, 1, 3, but the answer is 1, 2, 3.

The search for `pred` must stop at a link back to `cur`. A search that stops only at an empty link goes round the loop for ever.

Leaving the links in place is harder to notice. The list still comes out right, but the tree you hand back has a loop in it.

### Cost

The search for `pred` looks slow, but each right link belongs to the search of only one node. That node searches twice, once to lay its link and once to remove it. The walk itself follows each link at most once. So all the work together is O(n).

Only `cur` and `pred` are stored, so the extra space is O(1), not counting the output.
