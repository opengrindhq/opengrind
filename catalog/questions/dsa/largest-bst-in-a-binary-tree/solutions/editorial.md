## Check every subtree on its own

A tree can fail as a whole and still hold a large search tree lower down. So every node is a possible top, and we don't know which one wins.

The simplest way is to try them all. For one node, read its subtree in order: the left side, then the node, then the right side. A search tree read this way gives values that strictly rise. Any other tree gives a value that is not larger than the one before it.

The picture below does this on the first example. Watch the bottom row: it counts the nodes each walk reads.

<figure data-figure="each-subtree"></figure>

It is correct, because every subtree gets its own check. But the tree has 6 nodes and the walks read 14. Node 7 is read three times: under node 10, under node 15 and on its own.

On a chain of n nodes, the walks read n nodes, then n − 1, and so on. That is O(n²) time, about 50 million reads for 10,000 nodes. The list of values takes O(n) space.

## Pass each subtree's smallest and largest value up

A parent's walk reads again what its children's walks already read. We want each node to use what its children found out. So what must a child report?

### Its verdict and its size are not enough

The tempting answer is to compare a node with its two children, and trust them for the rest. The picture below runs that on `local-trap`. Watch the last step.

<figure data-figure="children-only"></figure>

It returns 5, but the answer is 2. Node 12 sits on the left of node 10, two levels down, and nobody compared them.

### Report the range

Every value on the left must be smaller than the node. If the largest one is, they all are. In the same way, only the smallest value on the right matters. So a subtree that is a search tree reports two things: its size, and its smallest and largest value.

A node's subtree is a search tree when all of this holds:

1. Both sides are search trees. An empty side counts as one.
2. The largest value on the left is less than the node's value.
3. The smallest value on the right is greater than the node's value.

Then its size is the two sizes plus one, and its range stretches to include both sides. The picture below runs this on the first example. Watch node 5 use two reports and read nothing else.

<figure data-figure="reports"></figure>

Deciding children before their parent is called post-order. The code lists every parent before its children, then goes through that list backwards. It needs no recursion, so a chain of 10,000 nodes can't overflow the call stack.

### Why it is correct

The three checks are the definition of a search tree, with "every value on a side" replaced by the one value most likely to break it. Every node is decided, so the largest subtree is never missed. A broken subtree breaks everything above it, so it has no range to pass on.

Here is the same pass on the tree that fooled the shortcut. This time node 5 reports the 12.

<figure data-figure="deep-value"></figure>

### The trap

The comparisons are strict. On `equal-values`, all three nodes hold 4, so only single nodes are search trees and the answer is 1. Code that lets equal values pass returns 3.

An empty side needs care too. The code gives it a range that can't fail: its largest value is below every real value, and its smallest is above every real value.

### Cost

**Time** is O(n). Each node is decided once, from two reports, with constant work.

**Space** is O(n), for the list of nodes and one report for each node.
