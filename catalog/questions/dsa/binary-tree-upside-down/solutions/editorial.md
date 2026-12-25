## Turn the left side over from the bottom

The rule moves three nodes. The hard part is the order, because every move writes over a link that may still be needed.

Look at what changes first. The left side of the tree is a chain, and it ends up running the other way. The picture below shows the first example before and after.

<figure data-figure="before-after"></figure>

So each node on the left side gives its left child two new links. The child's left link goes to the node's old right child. The child's right link goes to the node itself.

### Why not start at the top?

The first idea is to turn the root, then work down. The picture below tries it.

<figure data-figure="top-first"></figure>

The left child has only two slots, and both are still holding its own children. Writing the new links loses them, and everything below them.

### Start where the slots are empty

The bottom node of the left side has no children, so both its slots are free. Turn the node above it. That node's own two links are then out of date and can be cleared, so its slots are free for the next turn.

**Turning from the bottom means the two slots we write into are always empty.** A recursive call does this. The function first calls itself on the left child, then turns its own node.

The picture below runs it on the first example. Watch the slots: each green link leaves a slot that was empty.

<figure data-figure="turn-up"></figure>

### Why it's correct

When the call for a left child returns, everything from that child down is turned. That child is the last node of the turned part, with both slots empty. Hanging the old right child and the node itself there loses nothing, and the node becomes the new last one. The bottom node is returned unchanged by every call, so it comes out as the root.

Clearing the old links matters just as much. On `[3, 1, 2]`, node 1 gets 3 as its right child. If 3 keeps its old left link, it still leads to 1, and the tree has a loop.

An empty tree, or a root with no left child, has nothing to turn and is returned as it is.

### Cost

Each node on the left side is turned once, with four writes, so the time is O(n) for `n` nodes. The calls wait on each other all the way down the left side. That takes O(h) space, where `h` is the height of the tree.

A loop from the top can do it in O(1) extra space. It must save three things before it writes: the next left child, the node above, and that node's old right child. This is the same work as reversing a linked list, with one extra child carried along.
