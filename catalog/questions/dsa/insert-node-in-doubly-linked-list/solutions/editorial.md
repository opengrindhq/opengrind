## Walk to the gap and relink

Make the new node first, holding `val`. Its two neighbours after the insert are the node at position `k - 1`, which is just before the gap, and the node at position `k`, which is just after it.

If `k` is 0, there is no node before the gap. The new node becomes the head. Point its `next` at the old head, point the old head's `prev` back at the new node, and return the new node.

Otherwise, walk `k - 1` steps from the head to reach the node before the gap. Call it `before`. Let `after` be `before.next`. It is empty when `k` equals the length, so the new node goes at the end.

Now set four pointers. The new node's `prev` becomes `before`, and its `next` becomes `after`. The `next` of `before` becomes the new node. If `after` exists, its `prev` becomes the new node. The head does not change in this case.

The key point is the back pointer. Forward traversal finds the new node through `before`, but walking backward from the far side only works if `after.prev` is updated too.

Walkthrough on the list `[4, 9, 6]` with `k = 2` and `val = 3`. The walk takes `k - 1 = 1` step, so `before` is the 9. `after` is the 6. Link 9 to 3, 3 to 6, and point 6 back at 3. The result is `[4, 9, 3, 6]`.

The walk takes at most n - 1 steps, and the pointer updates are constant work. So the time is O(n) and the extra space is O(1).