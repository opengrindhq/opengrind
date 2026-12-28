## Walk level by level, checking both rules

A heap has to pass two rules, and each is about the whole tree. A tree can pass one and still fail the other. So we take them one at a time, then check both in a single walk.

### The order rule

Compare every parent with each child it has. If the parent is larger, a min-heap is impossible. If the parent is smaller, a max-heap is impossible. If they are equal, both are.

So start by assuming both kinds are possible, and let each comparison rule kinds out. The two flags `is_max` and `is_min` remember what is left. The picture below does this on the third example. Watch the two rows beside the tree: once a kind is ruled out, it never comes back.

<figure data-figure="two-kinds"></figure>

The flags must cover the whole tree, not one parent at a time. In this example, 9 is larger than both of its children and 5 is smaller than both of its own. Each looks fine alone, but together they fit neither kind.

### Order is not enough

It is tempting to stop there. The picture below runs only the order check on `gap-trap`. Every comparison passes, and the code never looks at the empty spot.

<figure data-figure="order-only"></figure>

### The shape rule

Read the tree one level at a time, left to right, and read a missing child too, as a gap. In a complete tree, every node comes before the first gap. **So one node read after a gap proves the tree is not complete.**

To read in this order, keep a queue: a waiting line where places join at the back and leave from the front. Reading a node adds its left and right child to the back, even when one is missing. This is breadth-first search, also called a level order traversal.

The picture below walks the second example. Watch the row of places read: a gap, then a node.

<figure data-figure="node-after-gap"></figure>

### Both in one walk

The walk visits every parent anyway, so it can compare each one with its children on the way. The picture below walks the fourth example, where both rules hold.

<figure data-figure="both-rules"></figure>

### Why it is correct

If the walk reaches the end, every node came before every gap. Then each level is full before the next one starts, and the last is filled from the left. If a node does follow a gap, the empty spot is on a higher level or to its left on the same one. Either breaks the shape rule.

For the order, every line between a parent and a child is compared once. A flag that is still true at the end was never contradicted, so that kind of heap holds everywhere.

Two near-misses fail here. If missing children are left out of the queue, no gap is ever read, and `gap-trap` returns true. If the order check uses `<` where it needs `<=`, an equal pair rules out nothing, and `equal-pair` returns true.

### Cost

A tree of `n` nodes has `n + 1` missing children. Each node and each gap joins the queue once and takes constant work, so this is O(n) time. The queue can hold about one level and that level's children. The widest level may have about half the nodes, so it takes O(n) space.
