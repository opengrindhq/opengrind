## Read the groups in level order and link them

A node may have many children, but a binary node holds only two links. So a parent can't point at all of its children. Something else has to.

### Two links are enough

Let each parent point at its first child only. The other children are now cut off, but every child still has a link to spare. The first child can point at the second, the second at the third, and so on.

The picture below does this to a tree whose root has three children. The nodes stay in place while the links change. Watch which nodes get cut off, and how the orange links reach them again.

<figure data-figure="two-links"></figure>

This is known as the left-child right-sibling form. Left means "my first child" and right means "my next sibling". Nothing is lost: to list a node's children, go left once, then keep going right.

### Reading the list

We don't need to build the given tree first. Each link we need sits inside one group. The first label in a group is the parent's left child. Each later label is the right child of the label before it.

We do need to know whose group we are reading. The groups come in level order, so keep a row of parents in that order. It starts with the root. When a group is read, its children join the end of the row. The next group always belongs to the next parent in the row. A row that is served from the front and filled at the back is a queue.

A map from label to binary node finds a parent's node when its turn comes.

The picture below runs this on the same tree. Watch the row of parents: its next label always owns the next group.

<figure data-figure="group-by-group"></figure>

### Why it's correct

Every node except the root is listed in exactly one group. So exactly one link leads to it, from its parent or from the sibling before it. The order inside the group decides which.

Two mistakes break this on `[1, 2, 3, 4, -1, -1, -1, -1]`, where node 1 has the children 2, 3 and 4. Without the right links, 3 and 4 disappear. With the left link on the last child, 4, nothing leads to 2, so 2 and 3 can't be reached.

A node with no children still has a group, a lone -1. Step past it too. Otherwise the next parent stops at that same -1 and seems to have no children either.

### Cost

The list has 2N numbers, and each is read once. Each label gets one node and at most one link leading to it. So the time is O(N). The map and the row of parents each hold N labels, so the space is O(N).
