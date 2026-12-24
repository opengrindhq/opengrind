## Number the nodes like a heap

A complete tree is about the whole shape. Each node can look fine by itself while a spot elsewhere is empty. So we need a way to say exactly where each node sits.

Give each node a number, level by level, as if no spot were empty. The root is 1. The left child of node number `p` gets `2p`, and the right child gets `2p + 1`. A heap stored in an array uses the same numbering.

Now count the nodes. If a tree of `n` nodes has no gap, its numbers are exactly 1 to `n`. If a spot is empty with a node after it, that number is skipped. Then some node must land past `n`.

The picture below numbers the second example, which has 4 nodes. Watch the row of allowed numbers: the last node lands past its end.

<figure data-figure="numbers"></figure>

### Why it is correct

No two nodes share a number. So `n` nodes with numbers up to `n` must use every number from 1 to `n`. That leaves no gap before the last node. If any number is above `n`, some smaller number has no node, and the tree is not complete.

Start from 1, not 0. From 0, a left child gets `2 × 0 = 0`, the same number as the root. The numbers come out too small, and on `right-only` the code returns true for a tree with a gap.

### Cost

One walk counts the nodes and a second checks the numbers, so this is O(n) time. The recursion goes as deep as the tree, so it uses O(h) space for a tree of height `h`. This is already fast. But it walks the tree twice, and it needs the count before it can check anything.

## Walk level by level and mark each gap

We can drop the numbers and use only their order. Read the tree level by level, left to right, and read a missing child too, as a gap.

In a complete tree, every node comes before the first gap. An empty spot on the last level has no node to its right, and there is no level below it. So once we have read a gap, a single node after it settles the answer.

To read in that order, use a queue: a waiting line where new items join the back and the next one leaves from the front. Reading a node adds its two children to the back, missing or not. This walk is called breadth-first search. One flag, `saw_gap`, remembers whether a gap has been read.

The picture below walks the first example. Watch the row of places read: first the nodes, then only gaps.

<figure data-figure="only-gaps"></figure>

The next picture walks the fourth example. There, a node turns up after a gap, and the walk stops at once.

<figure data-figure="node-after-gap"></figure>

### Why it is correct

If the walk ends without stopping, every node came before every gap. The levels are then full from the top, and the last one is filled from the left. If a node does follow a gap, a spot before it is empty. That spot is on a higher level, or to its left on the same level. Either one breaks the definition.

Two near-misses fail here. Returning true at the first gap never sees what follows, so it gets `right-only` wrong. Leaving missing children out of the queue means no gap is ever read, and every tree looks complete.

### Cost

Each node joins the queue once, and so does each of the `n + 1` missing children. That is O(n) time. The queue holds at most about one level and the children of that level, so it takes O(n) space. The walk also stops at the first node after a gap, without reading the rest.
