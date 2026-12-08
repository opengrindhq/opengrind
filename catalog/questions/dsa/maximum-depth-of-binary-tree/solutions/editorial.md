## Walk the tree level by level

Keep the nodes of the current level in a list. Each pass over the list counts one more level. Then build the next list from the children of the nodes in this one, skipping missing children. When a level has no nodes, the count so far is the depth.

Take the tree `[4, 2, 7, 1, null, null, 9]`:

| Level | Nodes | Depth so far |
|---|---|---|
| 1 | 4 | 1 |
| 2 | 2, 7 | 2 |
| 3 | 1, 9 | 3 |
| 4 | none | stop |

The answer is 3.

Each node is visited once, so the time is O(n). The list holds at most one level at a time, so the space is O(w), where w is the widest level. The walk is a loop rather than a recursion, so a chain of 10,000 nodes does not exceed the call stack.

Some tempting shortcuts are wrong. Following only the left side misses a deep right side. Stopping at the first leaf misses a deeper leaf elsewhere. Counting every node gives the size of the tree, not its height.
