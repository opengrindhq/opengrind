## Build the tree, then splice out the target

Inserting and listing are short walks. The hard part is the hole a delete leaves: the nodes below it need a parent, and the values must stay in search order.

### Why not leave the value out from the start?

It is tempting to drop the target from the list and build a tree from the rest. That tree holds the right values, but it can have another shape. A value that was a leaf may now come first and become the root.

<figure data-figure="shortcut"></figure>

This is the test `drop-trap`. The preorder list shows the shape, so the shortcut fails. We have to build the full tree and then change it.

### Insert each value

Every value starts at the root and walks down. It goes left when it is smaller than the node, right when it is larger. At the first empty place it becomes a leaf. The picture below builds the tree of the fourth example.

<figure data-figure="each-insert"></figure>

### Delete a node with at most one child

The same comparisons find the target. On the way down, remember the parent, because the parent holds the only link to the node.

<figure data-figure="no-child"></figure>

If there is one child, it goes into that link instead, with everything below it. If the target is the root, there is no parent, and the replacement becomes the new root.

### Delete a node with two children

One value must take the place and hold both sides. It must be larger than the whole left side and smaller than the rest of the right side. The next larger value is both, and it is the smallest one on the right. This value is called the in-order successor.

To find it, go right once, then left until there is no left child. In the first example, that is the right child itself.

<figure data-figure="right-child-rises"></figure>

In the fourth example it sits deeper, so it leaves a hole of its own. It has no left child, so filling that hole is the easy case: its right child moves up. Watch the list of links in the picture.

<figure data-figure="four-links"></figure>

### List what is left

Preorder writes a node before both its sides. A stack holds the nodes to come back to. Push the right child first, then the left, so the left side comes off first.

<figure data-figure="read-out"></figure>

### Why it's correct

The value that moves up fits between the two sides, so the order holds in its new place. A child that moves up stays on the same side of every node above it.

Two near-misses break the links:

- **Treating both cases as the deeper one.** On `example-1`, the smallest value is the target's right child. Linking it to that child makes 4 its own right child, and the listing never ends.
- **Forgetting the child of the value that moves up.** On `example-4`, 12 is lost if the left link of 14 is only cleared.

### Cost

An insert walks at most the height of the tree. Sorted values make one long chain, so the inserts take O(n²) time in the worst case. With values in random order, the tree is usually shallow, and they take about n log n steps.

The delete walks down one path, O(n) at most. The listing visits each node once, also O(n). The nodes and the stack take O(n) space. The walks are loops, so even a chain of 2,000 nodes needs no deep recursion.
