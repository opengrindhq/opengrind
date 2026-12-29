## Try every node as the root

The tree comes with no root. Pick one, and every link gets a direction: one end is the parent and the other is the child. Pick another, and some of those links turn round. So it isn't clear which nodes will work.

The simplest way is to try them all. Take a node as the root and walk the whole tree from it. A node's children are all its neighbours except its parent. If no node has more than two children, return that root. If one has, start again from the next node.

The picture below tries the fourth example. Each row holds the number of children of every node, for one root. Watch where the red number falls.

<figure data-figure="every-root"></figure>

This is correct, because it checks the rule itself. But one walk visits all `n` nodes, and we may need many walks. Almost half the nodes can have three neighbours, and all of those may come first. That is O(n²) time in the worst case. The links and the walk take O(n) space.

## Count neighbours and take a node with at most two

Every red number in that picture belongs to the root itself. No other node ever had three children. That is no accident.

Follow one walk to see why. The picture below hangs the tree of the third example from node 0. At each node, compare its neighbours with its children.

<figure data-figure="one-link-up"></figure>

Every node below the root has a parent, and the parent is one of its neighbours. A node has at most three neighbours, so at most two are left to be children. Only the root has no parent, so only the root can have three children.

So there is no need to walk at all. A node works as the root exactly when it has at most two neighbours. The number of neighbours of a node is called its **degree**.

To find every degree, read each edge once. An edge `[a, b]` makes `a` and `b` neighbours of each other, so it adds one to both counts.

<figure data-figure="count-ends"></figure>

Then look at the counts in order, and return the first node whose count is two or less.

<figure data-figure="first-fit"></figure>

### Why a node is always found

The `n - 1` edges have `2(n - 1)` ends in total. If every node had three neighbours, there would be `3n` ends, which is more. So some node has fewer than three, and the scan always stops at it. The `return -1` at the end is never reached.

### The trap

It is tempting to return node 0 without looking, because many trees do work from there. The test `two-stars` has a node 0 with three neighbours, so 0 is wrong.

A quieter mistake is to add one only to the first node of each edge. In the fourth example, node 1 is the first node of two edges and the second node of another. Its count comes out as 2, and the code returns 1. But node 1 has three neighbours.

### Cost

Reading `n - 1` edges and then at most `n` counts takes O(n) time. The counts take O(n) space, one number for each node.
