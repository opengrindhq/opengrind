## Flip each link as you walk

Walk the list with two pointers. The `current` pointer is the node being handled, and `previous` is the node before it in the new order, which starts as nothing.

For each node, first save the link to the next node, because changing the link would lose it. Then point the node back at `previous`, move `previous` onto this node, and move `current` onto the saved node. Each node is handled once.

When `current` runs out, `previous` holds the last node you touched. That node is the new front of the list, so return it.

Walking `[5, -3, 8]`: the first step points 5 at nothing and moves on; the second points -3 at 5; the third points 8 at -3. The last node touched is 8, so the answer is 8, -3, 5.

Time is O(n), since each node is handled once. Space is O(1), since only two pointers are kept. An empty list returns nothing, because `current` starts with nothing to handle.
