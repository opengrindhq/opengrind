## Walk both trees together

The copy must match the original, yet share no node with it. The hard part is not the values. It is putting each new node in the right place.

### The slow way

First make a new node for each original, and keep all of them in a list beside their originals. Then go through every child in the tree. Scan the list to find that child's copy and its parent's copy, and link the two.

This is correct, but each scan can read the whole list. With 10,000 nodes, that is around 100 million looks. In general it is O(n²) time for n nodes.

### A copy that isn't one

A tempting shortcut is to make a new root and give it the original root's children. The picture below does that on the first example. Watch the red nodes: each one sits in both trees.

<figure data-figure="keep-children"></figure>

The result has the right values and shape, but only its root is new. Change a value lower down in one tree, and the other tree changes too. So every node needs a new node of its own, all the way down.

### Keep each node with its copy

The slow way scans for something we had already. When we make a child's copy, we are working on its parent. If the parent's copy is also at hand, the new node can go under it at once.

So we never let a node wait alone. We keep a stack, a pile where the last item added leaves first. Each item is a pair: an original node and its copy. It starts with the root and the root's copy.

Each pass pops one pair and goes through the original node's children in order. For each child it makes a new node, adds it under the popped copy, and pushes the child with its copy. The picture below runs this on the same tree. Watch 4: it waits while the branch under 2 is copied, and its pair still knows where 9' belongs.

<figure data-figure="pair-walk"></figure>

This is a depth-first search: it finishes one branch before it goes to the next.

### Why it is correct

Every node except the root has exactly one parent. So it is pushed once, popped once and copied once. Its copy goes under its parent's copy, so the shape matches.

The order matches too. The stack pops the last child first, but siblings were already added in order when their parent was popped. If you add a copy only when its pair is popped, siblings come out reversed. The test `sibling-order` catches that.

An empty tree has no root to copy, so we return no root before the loop.

### Why not one copy per value

You might keep a table with one copy for each value, and reuse it. But two different nodes can hold the same value. The picture below runs that version on the test `trap-same-value`, where only the first 9 has a child.

<figure data-figure="one-per-value"></figure>

A tree needs no such table at all, because no node is ever reached twice.

### Cost

Each node is pushed and popped once, so the time is O(n). The copy itself takes O(n) space. The stack can hold almost n pairs, when the root has every other node as its child.

A recursive version is shorter and also O(n). Its calls go as deep as the tree, 1,000 here, which is about Python's default limit. The stack avoids that.
