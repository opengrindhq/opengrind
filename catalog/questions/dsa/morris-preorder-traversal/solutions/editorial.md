## Recursive walk

Going down a tree is easy, because every link points down. The hard part is getting back up without remembering the way.

Start with the version that ignores the space rule. A function records a node, then calls itself on the left child, then on the right child. That is the definition of preorder, so the order is right.

The picture below runs it on the fourth example. Watch the orange nodes. Their calls are still open, and that is how the walk gets back up to the right sides it skipped.

<figure data-figure="open-calls"></figure>

Each node is recorded once, so this takes O(n) time. One call stays open for each level above the current node. That is O(h) extra space, where h is the height of the tree. For a long chain it is every node, and the question allows only O(1).

## Temporary links

The open calls do one job: after a left side is finished, they lead back to its parent. We need that way back without extra memory.

The tree has room for it. From the left child, go right until there is no right child. The last node there has an empty right link. The picture below shows it for the root, and where to point it.

<figure data-figure="way-back"></figure>

Such a link is called a thread, and this walk is called Morris traversal. At each node, `cur`, there are three cases:

1. **No left child.** Record the node and go right.
2. **A left child, first visit.** Record the node, link the last node of its left side back to it, and go left.
3. **A left child, second visit.** Cut the link and go right. Record nothing.

How do we tell the two visits apart? The search for the last node tells us. It ends either at an empty right link, or at a link that already leads to `cur`.

In the picture below, watch the green nodes. Each one turns green once, the first time `cur` reaches it.

<figure data-figure="link-walk"></figure>

### Why it's correct

A node is recorded before the walk goes below it, so it comes before both its sides. The link back is followed only when the whole left side is recorded. So the right side comes last. Every link we add is cut on the second visit, which leaves the tree as it was given.

### The traps

The inorder version of this walk differs by one line: it records a node with a left child on the second visit. Use that here on the root 10 with children 5 and 15, and the list no longer starts with 10. Record on both visits, and the tree `[1, 2]` gives 1, 2, 1.

The search for the last node must also stop when it meets `cur`. Without that check, it follows the temporary link round and round, and never ends on `[1, 2]`.

### Cost

The walk reaches each node at most twice. The searches look like extra work, but each right link belongs to the search of only one node, and that node searches twice. So all the steps together are O(n) time. We keep two nodes, `cur` and `pred`, so the extra space is O(1), not counting the output.
