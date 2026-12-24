## Walk the tree one row at a time

We want the leftmost node of the deepest row, but we don't know which row is deepest until we have looked.

It is tempting to follow left children from the root and return the node where they end. That node is far to the left, but it may not be deep. The picture below tries it on the fourth example.

<figure data-figure="left-side"></figure>

So depth comes first, and left comes second. We have to know the whole deepest row before we can take its first node.

A node links only to its children, not to its neighbours in the row. But every node below the root is a child of some node one row up. So one whole row is enough to build the next one.

Keep the current row in a list, `row`, starting with the root. Read it from left to right. Add each node's left child, then its right child, to a new list, `below`. Skip a missing child.

If `below` has any node in it, a deeper row exists, so nothing in `row` can be the answer. Make `below` the new `row` and repeat. If `below` is empty, `row` is the deepest row. Return the value of its first node.

The picture below runs this on the same tree. Watch 26: it is first in its row and has no child, yet the walk goes on, because 27 and 33 have children.

<figure data-figure="rows"></figure>

This is breadth-first search, or BFS: a walk that finishes one row before it starts the next.

### Why it's correct

No node is missed, because each one is added when its parent is read. The order holds too. If `row` reads left to right, earlier parents add their children first, and each left child goes in before its right sibling. So `below` also reads left to right, and its first node is the one furthest left.

A near miss is to walk the same way and return the last node read. The last node of the deepest row is the one furthest right. On the tree `[5, 1, 8, null, null, 6, 9]` that returns 9, but the answer is 6.

### Cost

Each node joins one row and is read once, so the time is O(n) for n nodes. At most two rows are held at once. So the extra space is O(w), where `w` is the number of nodes in the widest row. In a full tree the last row holds about half the nodes, so the worst case is O(n).

### Going down one side first

Depth-first search, or DFS, goes down one side fully before the other, and it works here too. Visit the left side of every node before the right, and note each node's depth. The first node met at each new greatest depth replaces the answer, and a later node at the same depth does not.

It holds one path instead of whole rows, so its space is O(h), where `h` is the height of the tree. But a tree of 10,000 nodes can be one long chain. A function that calls itself on each child could then run out of call stack, the memory for calls still open. The row walk has no such risk.
