## Collect the kept values and rebuild

Walk the list once. Keep up to `m` values in an array, then step past up to `n` nodes without saving them. Repeat until the list ends. Finally, build a new list from the saved values.

This is correct and easy to check. It uses O(L) time for a list of L nodes, and O(L) extra space, since every kept value is copied.

## Relink in place

Start at the head. Walk to the last of the next `m` nodes you keep. That node should link past the next `n` nodes. So point its link at the node after the removed block, and carry on from there.

Each node is visited once. Removing a block costs nothing more than moving one link, and no values are copied. This is O(L) time and O(1) extra space.

On the first example, `head = [4, 8, 15, 16, 23, 42]` with `m = 1` and `n = 2`. Node 4 is the last of the one kept node. Skip 8 and 15, so 4 now links to 16. Node 16 is kept next. Skip 23 and 42, so 16 links to nothing. The walk ends, leaving `[4, 16]`.

If the list runs out during the skip, the link is set to the end and the walk stops. The same goes for the keep step, which stops at the last node.
