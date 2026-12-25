## Single pass with a shared position

The first value is the root. If its flag is false, it has two children, and the left one is the next value. But where is the right child? The whole left subtree comes before it, and we don't know how long that is.

A tempting guess is that both children sit just after their parent. Build the left subtree, then go back to the value after the parent and build the right one. The picture below tries this on the fourth example, `[20, 14, 35, 11, 27, 8, 16]`. Watch for red: a value read a second time.

<figure data-figure="go-back"></figure>

Four values were never read. A right child comes after the whole left subtree, not right after the parent.

The next thought is to search for the place where the left subtree ends. We don't have to. By the time the left subtree is built, all of its values have been read. So the first unread value must be the right child.

That gives one short routine. Take the next unread value and move the position on. If its flag is true, it is a leaf: return it. If not, build the left subtree, then the right one, with the same routine. Every call moves the same position, so each one starts where the last one stopped.

The picture below runs this on the same example. Watch the blue values: each time a left subtree is complete, `next` is already on the right child.

<figure data-figure="one-pass"></figure>

A function that calls itself on smaller parts like this is called recursion.

### Why it is correct

Preorder lists a node, then its left subtree, then its right subtree. The routine reads in exactly that order. A leaf reads one value and stops. A node with two children stops when its right subtree does. So every call reads the values of its own subtree, no more and no fewer.

The values themselves are never compared. They can repeat, and they need no order.

### Two mistakes to avoid

Each call must not get its own copy of the position. Then the right child reads from just after the parent again, as in the first picture. The `shared-index-trap` test catches it.

Cutting the values after the root into two equal halves fails too. The two subtrees can differ in size, as the five and one in our example do. The `uneven-split-trap` test catches it.

### Cost

Each value is read once, with constant work, so this is O(n) time for n nodes. The tree we return holds n nodes. The calls waiting for a child go as deep as the tree, at most about n / 2. Together that is O(n) space.
