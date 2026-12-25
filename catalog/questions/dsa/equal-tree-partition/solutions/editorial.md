## Sum below every edge

Any edge in the tree could be the one to remove, and nothing in the values says which.

But every edge has exactly one node just below it. Remove the edge, and that node leaves with everything under it: its subtree. So trying every node except the root tries every cut.

First add up the whole tree. Then, for each cut, walk the piece below it and add up its values. The rest of the tree holds whatever is left of the whole.

The picture below runs this on the fourth example. Watch the "nodes read" column. The piece under -1 is read in full, and then most of it is read again for the next cut.

<figure data-figure="try-cuts"></figure>

It is correct, because each piece is added up in full. The cost depends on the shape. A node is read once for its own cut and once more for each cut above it. A balanced tree has few levels, so that is O(n log n). In a chain of 10,000 nodes with no good cut, the walks read about 50 million. That is O(n²) time, with O(n) space for the list of nodes.

## Subtree totals in one pass

Look at what a walk adds up: the node's own value, everything on its left, and everything on its right. Those last two are the totals of its children's subtrees. If they are ready, the node's total takes one short sum.

So handle every child before its parent. Visiting a tree in this order is called a post-order traversal.

The picture below runs it on the same tree. Each finished total stays beside its node. Watch what a parent reads: its children's totals, and nothing deeper.

<figure data-figure="totals"></figure>

The root's total is the sum of the whole tree. Every other node's total is the piece that its cut takes off. So each cut now costs one look and one subtraction.

<figure data-figure="read-cuts"></figure>

The cut that works is above the 4, two levels down. Code that tries only the root's two edges returns `false` here, and on `deep-cut-trap` too.

### Getting the order without recursion

A chain of 10,000 nodes can overflow the call stack, so the code uses a list. It walks the tree once with its own stack, writing each parent before its children. Read backwards, that list gives every child before its parent.

### The root is not a cut

If the two pieces are equal, each is half of the whole. So an odd sum always means `false`. An even sum promises nothing.

The tree below sums to 0, which is even, and no cut works. It holds a second trap. The root's own total is 0, and 0 taken from 0 leaves 0. Code that checks the root as well calls that a match and returns `true`.

<figure data-figure="no-cut"></figure>

That is why the check skips the first node in the list. It also settles a tree with one node: there is nothing left to check, so the answer is `false`.

### Why it is correct

A leaf's total is its own value. Any other node adds totals that are already correct, and its two sides share no node. So every total is right, up to the root. Each edge is then checked once, through the node below it, so no cut is missed.

### Cost

Each node is listed once, added up once and checked at most once. A hash map lookup is constant on average, so this is O(n) time. The list and the stored totals hold one entry per node, so it is O(n) space.
