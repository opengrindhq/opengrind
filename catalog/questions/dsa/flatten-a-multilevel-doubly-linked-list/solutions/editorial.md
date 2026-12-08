## Collect the nodes in the new order, then re-link them

Walk the structure in the order the answer needs: a node, then its child list in full, then the node after it. A stack does this neatly. Push the next node, then the child, so the child is popped next. Write the nodes into a list in that order.

Then go through the list once more. Each node gets its `prev` from the node before it, its `next` from the node after it, and a `child` of `null`. This is O(n) time, but the list holds every node at once.

## Flatten each child list, then splice it in (optimal)

Walk the list from the head. Keep a note of the node after the current node, since splicing will replace that link. If the current node has a child, flatten the child list first, using the same method on it. The flattened child list now has a last node. Hang it in place: the node's `next` points at the child, the child's `prev` points back at the node, the child list's last node's `next` points at the saved node, and that node's `prev` points back at the child list's last node. Clear the child pointer. Then carry on from the saved node.

Take example 2, with node 1 holding child 2, and 2 holding child 3, and 4 after 1:

- At 1, flatten the child list `[2 with child 3]`. Inside it, 2 has child 3, so splice 3 after 2. The list is now `2, 3`, with last node 3.
- Splice `2, 3` after 1, so the list is `1, 2, 3`, and re-attach 4 after 3.

The answer is 1, 2, 3, 4. Time is O(n), with one visit per node. Space is the recursion, one call for each level of nesting, so O(d).
