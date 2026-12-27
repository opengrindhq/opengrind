## Walk to the node before the last

The last node is easy to find: follow the links until they run out. The hard part is that the link into it belongs to the node before, and a singly linked list can't step back.

You could copy every value into an array, move the last value to the front and build a new list. That is correct, but it stores all `n` values again to change one place.

Look at what really changes. In `1 → 2 → 3 → 4 → 5`, the links between 1, 2, 3 and 4 are already right. Only two links are wrong:

- 4 must stop leading to 5, because 4 is the new end.
- 5 must lead to 1, because 5 is the new front.

So we need to hold two nodes: the last one, and the one before it. If we stop on the node before, the last node is one link away. If we stop on the last node, we have gone one too far.

### Find where to stop

Let `prev` start on the head. To know whether the next node is the last, look one link past it. If a node is there, the next node is not the last, so `prev` can move. If nothing is there, stop.

In code that test is `prev.next.next`. The picture below walks the first example. Watch the blue box, two links after `prev`.

<figure data-figure="walk"></figure>

### Change the two links

Now `prev` is on 4. Save the last node in `last` first, because the link we are about to clear is the only way to reach it. Then clear the link out of `prev`, and point `last` at the old head.

The picture below makes the changes one at a time. The row under the list shows what you would read starting from `last`.

<figure data-figure="relink"></figure>

The new list starts at `last`, so that is what we return. Returning `head` would give `1, 2, 3, 4`, with the 5 missing.

### Why it is correct

`prev` moves only when the next node has another node after it. So the walk can't pass the node before the last, and it stops there. From then on the first `n - 1` nodes keep every link between them, so their order can't change. The last node goes in front of them.

The step people forget is clearing the link out of `prev`. Then 5 leads to 1, and 4 still leads to 5. The list has become a circle, and reading it never ends.

### Lists with no node before the last

An empty list has no last node. A list of one has a last node, but no node before it. The test `prev.next.next` would read a link from nothing and crash. Both lists are already right, so return `head` before the walk starts. Code without that check fails on `[9]`.

Two nodes need no special case. In `[3, 8]` the head is already the node before the last, so the walk takes no steps.

### Cost

`prev` passes each node at most once, and changing two links takes constant work. The time is O(n). We keep two extra variables however long the list is, so the space is O(1).
