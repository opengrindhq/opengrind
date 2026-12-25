## Walk each node's subtree

Every node has a subtree sum, and a sum near the top covers a lot of nodes. The work is in getting all the sums without adding the same values over and over.

The simplest way does repeat it. Take each node as the top, walk everything below it, and add up the values. Count how often each sum comes up, then return those with the highest count.

The picture below runs this on the fourth example. Watch the "nodes read" column. The first walk reads the whole tree, and every later walk reads nodes that were read before.

<figure data-figure="each-subtree"></figure>

It is correct, because each subtree is added up in full. The cost depends on the shape. A node is read once for itself and once for every node above it. A balanced tree has few levels, so that is O(n log n). In a chain of 10,000 nodes, the walks read about 50 million. That is O(n²) time, with O(n) space.

## Work up from the leaves

Look at what a walk adds up: the node's own value, everything on the left, and everything on the right. The left part is exactly the left child's subtree sum, and the right part is the right child's. So if the children's sums are ready, a node's sum is its own value plus two numbers.

That fixes the order: every child before its parent. Visiting a tree this way is called a post-order traversal.

The picture below runs it on the same tree. Each finished sum stays beside its node. Watch the parents: they use those numbers and look no deeper.

<figure data-figure="children-first"></figure>

The counts live in a hash map, from each sum to how often it has come up. A new sum adds one to its entry.

### Getting the order without recursion

A chain of 10,000 nodes can overflow the call stack, so the code uses a list. It walks the tree once with its own stack, writing each parent before its children. Read backwards, that list gives every child before its parent.

### Return every tie

After the last node, find the highest count and return every sum that has it. The highest count can be 1. Then all the sums are answers, as in the tree below.

<figure data-figure="tie"></figure>

Code that returns the first sum with the highest count gives one number here instead of three.

### Why it is correct

A leaf's sum is its own value. Any other node adds sums that are already correct, and its two sides share no node. So nothing is missed or added twice, all the way up to the root. The root is counted like any other node. Leave it out, and a root of 4 with children 1 and 3 returns only 1 and 3, without the 8.

### Cost

Each node is written to the list once and added up once, with constant work each time. A hash map lookup is constant on average, so this is O(n) time. The list, the finished sums and the counts each hold at most one entry per node, so it is O(n) space.
