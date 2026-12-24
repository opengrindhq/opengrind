## Insert each value into a search tree

A tree has a shape as well as values, and the string must carry both. For a plain binary tree, that means writing a marker for every missing child. A search tree lets us write less.

Sorted order is not enough: a chain and a balanced tree can hold the same sorted values. So write each node before its children: the node, then its whole left side, then its whole right side. This order is called preorder.

The picture below writes the first example with a stack, a pile where the last node put on comes off first. Watch 7: it waits until the whole left side is written.

<figure data-figure="write"></figure>

The string is `5 2 3 7 6`. It says nothing about missing children, and it doesn't need to.

To rebuild, start with an empty tree and insert the values in that order. Each one walks down from the root, left if it is smaller and right if it is larger, to the first empty place.

<figure data-figure="insert"></figure>

It is correct, because a node is always written before everything under it. When a value arrives, all the nodes above it are already in place, and the comparisons lead it to its own parent.

The waste is that every value starts at the root again. In a tree that is one long chain, each value walks past all the others. For 10,000 nodes that is about 50 million comparisons. Rebuilding takes O(n²) time there, and O(n × depth) in general. Space is O(n), for the string, the values and the stack.

## Preorder, rebuild with a stack

Most of that walk is not needed, because the string writes a node's left side in one block. Once a value larger than a node arrives, that node's left side is over for good.

So call a node open while its left side can still grow, and keep only the open nodes, newest on top. Each open node is on the left of the one below it on the stack, so the smallest is always on top.

A new value is compared with the top open node:

- If the value is larger, that node's left side is over. Close it by taking it off, and compare with the next one.
- If the value is smaller, or no open node is left, stop closing.

If any node closed, the value is the right child of the last one closed. If none closed, it is the left child of the top node. Either way, the new node goes on the stack.

The picture below rebuilds the same tree. Watch 7: it closes 3 and then 5, and hangs from 5.

<figure data-figure="open-nodes"></figure>

### Why each value lands in its place

A value smaller than the top node belongs in its left side. The top node was written just before it, so that side is still empty, and the value starts it.

Now suppose the value closed some nodes. It is larger than the last one closed, so it belongs on the right of that node. The nodes closed earlier are on that node's left, where the value is too large to be. The next open node, if there is one, is larger than the value, so the value stays on that node's left. Only one place is left: the right of the last node closed.

Closing only one node is a near miss. On the `balanced-seven` test, 3 would close 1 and hang under it, but it belongs on the right of 2.

An empty tree writes an empty string. Check for that first, because there is no first value to make the root.

### Cost

A value may close many nodes, but each node goes on the stack once and comes off at most once. So all the closing together takes at most n steps. Writing and rebuilding are both O(n) time. The string and the stack hold at most n items, so space is O(n).
