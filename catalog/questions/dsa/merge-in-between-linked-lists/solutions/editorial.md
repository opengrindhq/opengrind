## Walk to the gap and relink three pieces

Taking nodes out of a linked list is easy. The hard part is not losing the nodes behind them. A node can only be reached through the link that leads to it, so a link changed too early can cut off the rest of the list.

One safe way is to copy every value into an array, replace the slice, and build a new list. It works, but it stores every node a second time. Nothing here needs copying, because almost every link is already right.

Think of the answer as three pieces: the start of `list1`, all of `list2`, and the end of `list1`. Inside each piece, the links stay as they are. Only the two joins are new:

- the node before the gap must lead to the head of `list2`;
- the last node of `list2` must lead to the first node after the gap.

So we find the nodes at those joins first, and write the two links last.

**`before`** is at position `a - 1`. The head is position 0, so that takes `a - 1` steps from the head.

**`after`** is at position `b + 1`, the first node we keep. Start it from `before`, since that part is already walked. From position `a - 1` to `b + 1` is `b - a + 2` steps.

**`last`** is the end of `list2`. We aren't given its length, so walk until a node has no next.

The picture below removes positions 2 to 3 of `[6, 3, 8, 1, 7, 4]` and puts `[20, 30]` there. The lower row reads the list from its head. Watch it when the first link is written: 7 and 4 disappear, and only `after` still leads to them.

<figure data-figure="splice"></figure>

### Why it's correct

The new list runs from the head to `before`, through all of `list2`, then on from `after`. That is positions 0 to `a - 1`, then `list2`, then position `b + 1` onward: exactly what was asked. The removed nodes may still link to each other, or into the list, but nothing in the list leads to them.

No special cases are needed. `a` is at least 1, so there is always a node before the gap, and the head never changes. `b` stops short of the last node, so `after` is always a real node.

### Off by one

The common mistake is to count the head as position 1. Then `before` takes one step too many. The next picture runs that version on the same lists.

<figure data-figure="one-late"></figure>

The list it returns has the right length and no broken link, so it looks fine. But 8 stayed and 7 was lost. The test `removal-in-middle` catches it. To check your own count, try `a = 1`: `before` should not move at all.

### Cost

Finding `before` and `after` takes `b + 1` steps along `list1` in total. Finding `last` walks `list2` once. With `m` nodes in `list2`, that is O(b + m) time. We keep three nodes and a few numbers, so it is O(1) space.
