## Bottom-up post-order validation

A tree can fail as a whole and still hold a good search tree lower down. So every node is a possible top, and we don't know which one wins.

The simplest way is to check each subtree on its own. For every node, walk everything below it, test the order and add up the values. That is correct, but a node is walked again for every node above it. On a chain of 40,000 nodes that is about 800 million visits, or O(n²) time.

A parent's walk repeats what its children's walks already found. We want each child to report what it found, so the parent never looks further down. What must that report hold?

### The verdict and the sum are not enough

The tempting answer is to compare a node with its two children, and trust them for the rest. The picture below runs that on the last example. Watch what happens at node 4.

<figure data-figure="children-only"></figure>

It returns 35, but the answer is 27. Node 6 sits on the left of node 4, two levels down, and nobody compared them.

### Report the range too

Every value on the left must be smaller than the node. If the largest one is, they all are. In the same way, only the smallest value on the right matters. So a search tree reports its sum, its smallest value and its largest value.

A node's subtree is a search tree when all of this holds:

1. Both sides are search trees. An empty side counts as one.
2. The largest value on the left is less than the node's value.
3. The smallest value on the right is greater than the node's value.

Then its sum is the node's value plus the two sums. Its range stretches to include both sides. The picture below runs this on the same tree. This time node -3 reports a range that includes the 6, and node 4 sees it.

<figure data-figure="reports"></figure>

Watch node -3 for another reason. It is a search tree of two nodes, yet it adds up to less than the 6 alone. Values can be negative, so a larger search tree may have a smaller sum. That is why we compare every search tree with the best, not only the largest ones.

Deciding both children before their parent is called post-order.

### Why it is correct

The three checks are the definition of a search tree. "Every value on a side" is replaced by the one value most likely to break the rule. Every node is decided, so no subtree is missed. A subtree that failed makes everything above it fail, so it needs no sum or range.

### The traps

**The best starts at 0**, not at the first sum. The empty tree is a search tree with sum 0. On `all-negative-trap` every value is below zero, and the answer is 0.

**The comparisons are strict.** A value equal to the node's may not sit on either side.

**An empty side must never block its parent.** The code reports a smallest value above every real value, and a largest value below every real value. Then both comparisons pass with no special case.

### Cost

**Time** is O(n). Each node is decided once, from two reports, with constant work.

**Space** is O(h), where h is the height of the tree, for the calls waiting on the stack. A balanced tree keeps that near log n. A chain makes it n, which is why the Python code raises its recursion limit.
