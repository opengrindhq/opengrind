## Inorder values, then fill row by row

In a search tree the smallest value is at the bottom left. In a min-heap it belongs on the root. So most values have to move, and each one needs the right new node.

The question fixes the order of the new nodes: row by row, smallest value first. So we need two things. One is the values in rising order. The other is a walk that visits the nodes row by row.

### Read the values in order

We could collect the values in any order and sort them. That takes O(n log n) time, and it ignores what we were given.

A search tree is already in order. Everything on a node's left is smaller, and everything on its right is larger. So read the left side first, then the node, then the right side. This walk is called an inorder traversal.

The picture below reads the fourth example. Watch the row: it only rises.

<figure data-figure="read-values"></figure>

### Write them back row by row

Now visit the nodes from the top row down. Keep a queue, a line where nodes join at the back and leave from the front. The root is in it first. Each node we write puts its children at the back, so a whole row is written before the row below it. This walk is called a level-order traversal.

In the picture below, the two rows under the tree line up. The first node in line gets the first value, the second node gets the second, and so on. Written nodes stay in the row, in blue.

<figure data-figure="fill-rows"></figure>

The code copies the values into `vals` before it writes any. Without the copy, a write would destroy a value we still need. On `example-1` the root's 30 becomes 10, and then the left child would read 10 instead of 30.

### Why it is a min-heap

A node joins the queue only when its parent is written. So every parent is written before its children. The values are handed out in rising order, so the parent's value is smaller. That holds at every node, which is the heap rule.

### Return the list

The answer is not the row-by-row order. It is the preorder of the new tree, so one more walk collects it.

<figure data-figure="read-out"></figure>

### The order that fails

Writing the values in preorder also puts every parent before its children. The result is a min-heap, but not the one the question asks for. The picture below fills the fourth example that way, beside the tree we want.

<figure data-figure="preorder-goes-wrong"></figure>

Small trees hide this mistake. With two or three nodes, preorder and row by row are the same order. The hidden test `five-sorted` catches it.

### Cost

The three walks visit each node once, so the time is O(n). The values, the queue and the answer each hold up to `n` items, so the space is O(n).

Two of the walks use recursion. That is safe here, because a complete tree is shallow: 100,000 nodes fill only 17 rows.
