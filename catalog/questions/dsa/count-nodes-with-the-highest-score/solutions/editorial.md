## Remove each node and measure the pieces

A node's score depends on pieces that can be anywhere in the tree. The `parents` list doesn't tell us how big any of them is.

The plain way is to do what the question says. Take out one node. Each of its neighbours, its children and its parent, now starts a piece of its own. Walk through each piece, count its nodes, and multiply the counts.

Keep the best score so far and how many nodes reached it. A higher score starts the count again at 1. An equal score adds 1.

The picture below does this on the third example. Watch how much of the tree is tinted at every step.

<figure data-figure="every-removal"></figure>

This is correct, because no two pieces share a node and no piece is skipped. But each removal walks through all the other nodes. For 100,000 nodes that is about 10 billion visits. The time is O(n²), and the space is O(n).

## Count the nodes under each node, bottom up

The walks count the same groups of nodes again and again. The picture below takes out node 5 and asks where each piece comes from.

<figure data-figure="three-sides"></figure>

Call the number of nodes at or under a node its size. **A removed node leaves one piece for each child, as big as that child's size, and one piece above it, with `n` minus its own size.** So once every size is known, a score is at most two multiplications.

### First pass: the sizes

A node's size is 1 for itself, plus the sizes of its children. So the children must be finished first.

The labels don't give us that order, so we make one. Start a list with the root, then add the children of each node in the list, one after another. This is breadth-first order, and it puts every parent before its children. Read backwards, it puts every child before its parent.

In the picture below, each node adds its finished size to its parent's.

<figure data-figure="count-under"></figure>

### Second pass: the scores

Now take each node in turn and multiply the sizes of its pieces. The picture below reads only the tinted numbers and never walks. The green scores equal the best so far, so the count is the number of green cells.

<figure data-figure="score-each"></figure>

### Why it's correct

Every other node is either under exactly one child or not under the removed node at all. So the pieces cover the rest of the tree with nothing counted twice. In the first pass, a node is added to its parent only after all its own children were added. So each size is final when it is used.

### Near misses

**Going by label.** Adding sizes from the biggest label down looks like a shortcut for the order. The picture below runs it on `parents = [-1, 3, 1, 4, 0]`, where it returns 1 and the answer is 3.

<figure data-figure="label-order"></figure>

**Multiplying by the empty piece.** Nothing is above the root, so `n` minus its size is 0. Multiplying by that makes the root's score 0. In the second example the root ties for the best, and this mistake returns 2 instead of 3.

**A 32-bit score.** Three pieces of about 33,000 nodes multiply to more than 30 trillion. Use a 64-bit integer in C++ and Java.

**Recursion.** A recursive function can count the sizes too. But a path of 100,000 nodes nests 100,000 calls, which can run out of stack. The stored order avoids that.

### Cost

Each node joins the order once, adds its size to one parent, and is scored from at most three numbers. That is O(n) time. The lists of children, the order and the sizes take O(n) space.
