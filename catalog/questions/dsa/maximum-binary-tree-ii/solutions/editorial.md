## Read the list back and rebuild

We know what to do with a list: add `val` at the end and build the tree again. But we were given the tree, and not the list.

The tree still holds the list, though. Everything on a node's left came before it, and everything on its right came after it. So read the left side, then the node, then the right side. This order is called an inorder traversal.

The picture below reads the first example this way, then adds the new number.

<figure data-figure="read-back"></figure>

Now build the longer list into a maximum tree. Find the largest value, make it the root, and treat the values on each side the same way.

The picture below does this. Watch the colours: orange and green pieces hold the new number, and blue ones don't.

<figure data-figure="rebuild"></figure>

This is correct, because it does exactly what the question says. But finding each largest value means scanning its piece again. When the list only rises, each piece is just one value shorter than the last. So the time is O(n²) at worst. The list and the new tree take O(n) space.

With 100 nodes that is fast enough. But look at the finished picture again. Five of the eight nodes are blue, and we built all of them only to get back what we had.

## Walk down the right side

The new number is last in the list, so no number has it on its left side. That means **only the right edge of the tree can change**: the root, its right child, that node's right child, and so on.

So start at the root and compare it with `val`:

- **The node is larger.** It stays above `val`. Since `val` came after it, `val` belongs on its right. Go to the right child and ask again.
- **The node is smaller.** `val` takes its place. Everything under that node is smaller than `val` and came before it. So the whole subtree becomes the left child of `val`.

The picture below runs this on the same tree. Watch 5 in the last step: it moves down with both its children.

<figure data-figure="walk"></figure>

Each call returns the node that now heads its part of the tree, and the caller stores it as its right child. If the root itself is smaller than `val`, the first call returns the new node, and that is the new root.

There is one more case. Every node on the right edge may be larger than `val`. The last example is like that, and the picture below runs it.

<figure data-figure="off-the-end"></figure>

### Why the result is right

Two things must hold. Every node must be larger than all the nodes under it, and reading the tree in order must give the longer list.

The nodes above `val` are larger than it, because the walk passed only those. The node below `val` is smaller, and so is everything under it. Nodes also stay in list order: `val` has nothing on its right, so it is read last.

A common slip is to stop too early and put `val` straight under the root. With root 10, right child 9 and `val` 5, that leaves 9 below 5. The last example catches it.

Another is to hang the smaller node on the right of `val`. That says it came after `val` in the list, but `val` is last. In the first example, 5 would then be read after 6.

### Cost

The walk visits each node on the right edge at most once. If the tree is one long right side, that is all n nodes, so the time is O(n). It is often far less.

Each step down is a call waiting for its answer, so the space is O(n) at worst too. A loop that remembers the last larger node does the same walk in O(1) space.
