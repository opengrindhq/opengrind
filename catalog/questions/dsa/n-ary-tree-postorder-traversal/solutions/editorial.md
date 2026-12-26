## Stack walk, then reverse

You reach the root first, but its value comes last. Every node has to wait until everything below it is written.

Recursion can do that waiting for you: call the function on each child in order, then write the node. It takes O(n) time, and it is a fine first answer. But every level of the tree keeps a call open. This tree can have 1,000 levels, and Python's default limit is about 1,000 open calls. So we want a walk that keeps its own list of waiting nodes.

### Read the answer backwards

The hard part is the waiting, so look for an order where nothing waits. Take the answer for the first example and read it from its end.

<figure data-figure="read-backwards"></figure>

Backwards, each node comes before everything below it, and the children come from right to left. We can write a node the moment we take it. At the end, reverse the list once.

### Let the last child come out first

The nodes still to visit wait on a stack, a pile where the last node added is the first one taken off. Take the top node, write its value, and push its children in their stored order. The last child lands on top, so it comes out first. That is the right-to-left order we need.

The picture below runs this on the first example. Watch nodes 8 and 9: they wait at the bottom of the stack until everything below node 2 is written.

<figure data-figure="stack-walk"></figure>

### Why it's correct

A node's children go on top of every node already waiting. So everything below the node is written before any of those, and each subtree stays in one unbroken block. In each block the top node is first, and its children follow from last to first. Reversing the list turns both rules around: the top node is last, and its children go from first to last.

The push order is easy to get wrong. A preorder walk pushes the last child first, so the first one ends on top. Do that here and the reversed list has siblings from right to left. For a root 1 with children 3, 2 and 4, it gives `[4, 2, 3, 1]`, and the answer is `[3, 2, 4, 1]`.

Push every child, too. A binary tree walk copied over handles only two, and in that same tree it never writes 4.

### Cost

Each node is pushed once and taken off once, so it takes O(n) time. The backwards list holds all n values until the end. The stack can also grow large: a root with 9,999 leaves pushes them all at once. So the space is O(n).
