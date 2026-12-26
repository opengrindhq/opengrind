## Walk in order and relink

The new links have to live in the same two pointers that hold the tree together. Change a pointer too early, and part of the tree can no longer be reached.

One safe way is to change nothing during the walk. Collect the nodes in a separate list, in the order asked for, then link each neighbouring pair. That order, left side, node, right side, is called in-order. This takes O(n) time, but also O(n) extra space for the list.

We can link during the walk instead, because each pointer is finished with in time:

- **The left pointer** leads into the left side. By the time we reach the node itself, that whole side is in the list. So its left pointer is free.
- **The right pointer** is changed when the next node joins the list. That node is found by going right first, if there is a right child. So the old pointer has been used by then.

So walk in order and keep one extra variable, `prev`, the node that joined last. When a node joins, point its left at `prev` and the right of `prev` at it. The first node to join is the head.

A recursive walk works, but a tree here can be 100,000 levels deep, and that many open calls may crash. So we keep the waiting nodes on a stack, where the last one put on is the first taken off.

The picture below runs this on the fourth example. Watch the two pointers of node 1. Its left one moves from 2 to 5, and one step later its right one moves from 3 to 6.

<figure data-figure="relink-walk"></figure>

### The traps

Return the head, not the root. The root is first only when it has no left child. On the tree `[3, 2, null, 1]`, the list starts at 1.

Don't clear a node's right pointer when the node joins the list. On `[1, null, 2]`, that loses node 2 and returns a list of one. The code reads the right child into `nxt` before it links anything, which is the safe habit.

### Cost

Each node goes on the stack once and comes off once, so the time is O(n). The stack never holds more nodes than the tree has levels. So the extra space is O(h), where h is the height, and that is O(n) for one long chain of left children.

## Threaded walk in order

The stack did one job: it led us back up to a node once its left side was done. A pointer inside the tree can do that instead.

Take a node with a left side. The last node of that side is found by going right from the left child until there is no right child. Its right pointer is empty, so point it at the node above before going down. When the walk reaches that last node, this temporary link leads back up. Adding such links is called threading, and this walk is known as Morris traversal.

Each node with a left side is now met twice. The first time, we lay the link and go left. The second time, the search from its left child ends at a pointer back to the node itself. That says the left side is done, so the node joins the list.

<figure data-figure="threaded-walk"></figure>

Look at where the orange links are. The last node of a left side comes just before the node above it, so each temporary link runs where the list needs a link anyway. The code clears it, then writes the same link again for good.

### Cost

There is no stack, only a few variables, so the extra space is O(1).

The time depends on the shape. On the second meeting, the search follows right pointers that are already links of the list. It can pass many more nodes than the first search did. On a tree that is one long path turning left, then right, then left again, the searches add up to about n²/4 moves. So this version is O(n²) in the worst case, and far too slow there for 100,000 nodes.

The second search can be avoided. Clear a node's left pointer right after laying its link and stepping left. When the walk comes back, the node has no left child, so it joins the list at once. That makes it O(n) time with O(1) space.
