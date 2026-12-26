## Walk the whole tree on every call

The values must come out in increasing order, but a tree does not store them in a line. The next value may be below the current node or above it. And here we must also be able to go back.

One rule helps. At any node, everything in its left subtree is smaller and everything in its right subtree is larger. So visit the left subtree, then the node, then the right subtree, and do the same inside each. This is an in-order walk, and it meets the values in increasing order.

The simplest iterator keeps only the root and a position, `pos`. It starts at -1, one place before the first value. Each move changes `pos` by one, walks the tree to build the list, and returns the value at that place.

<figure data-figure="walk-again"></figure>

The answers are right, but almost all the work is repeated. Each `next`, `prev` and `has_next` visits all `n` nodes, so it takes O(n) time and O(n) space. With 100,000 nodes, 10,000 such calls visit a billion nodes.

## Store the values once, then move a position

The tree never changes, so every walk builds the same list. Do the walk once, in the constructor, and keep the list.

The walk uses its own stack, a pile where the last node added comes off first. It holds the nodes passed on the way down and not written yet. Watch the list below: each value goes in only after everything smaller.

<figure data-figure="write-once"></figure>

After that, the tree is not needed. `next` adds one to `pos`, `prev` takes one away, and each reads one place.

<figure data-figure="move-position"></figure>

### Why it is correct

A node is written after its whole left subtree and before its whole right subtree. This holds at every node, so the list is in increasing order and holds each value once. The neighbours of a place in the list are therefore the next smaller and next larger values in the tree.

The two checks only look at the ends of the list. `has_next` is true when place `pos + 1` is in the list. `has_prev` is true when `pos` is at least 1. At -1 and at 0, no value lies before the position.

### Two checks that go wrong

It is tempting to write `has_prev` as `pos >= 0`. That is wrong on the smallest value, as `edge-single-node` shows.

<figure data-figure="first-value-trap"></figure>

The other slip is to ask whether the current node has a right child. A node without one can still have a larger value above it. The test `edge-no-prev-after-first` catches this.

<figure data-figure="right-child-trap"></figure>

### Cost

The constructor puts each node on the stack once and takes it off once, so it takes O(n) time. Every call after that is O(1).

The list takes O(n) space, and the stack can also reach O(n) on a long chain to the left. The first approach needs that much too, but only while a call runs. Here we keep it for good, and it buys the fast calls.

A recursive walk gives the same list, but its depth is the height of the tree. On a chain of 100,000 nodes that is 100,000 open calls. The runner here allows it, but an ordinary call stack would overflow. The loop avoids that.
