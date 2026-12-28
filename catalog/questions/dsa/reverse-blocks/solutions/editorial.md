## Reverse each block in place

A size says where a block should end. But the list may end first, so the size alone can't be trusted. And each reversed block must be joined to the list on both sides.

### Start with an array

Copy the values into an array. Reverse each block by position, then build a new list.

This is correct, and it takes O(n) time for `n` nodes. It also takes O(n) extra space, for the array and the new nodes. But the nodes we need are already in the list. Only some of their links must change.

### Count before you change anything

For each size, walk ahead and count the nodes that are really there. Stop at `size` nodes, or at the end of the list. Then reverse exactly the nodes counted, so a short block needs no code of its own.

The walk stops on `end`, the node just after the block. We also keep `prev`, the node just before it. The first block has no node before it, so we put a placeholder, called a dummy node, in front of the head.

The picture below runs sizes `[3, 4, 1]` on five nodes. Watch the second row of the table, where the size and the count differ.

<figure data-figure="blocks"></figure>

### Turn one block

The block's first node will end up last. So it must lead to `end`. That is why `rev_prev`, the node each turned node links to, starts on `end` and not on nothing.

Then take the nodes one at a time. Save the next node, link this one to `rev_prev`, and move `rev_prev` onto it. At the end, link `prev` to `rev_prev`.

The picture below shows every link. Watch the lower row: it loses nodes while a block is being turned, and gets them back at the join.

<figure data-figure="links"></figure>

`prev` then moves to `first`, the node that came first and is now last. If it moves to the block's new front instead, the next block starts in the wrong place, and `example-1` fails.

### When the sizes run out

The loop runs once per size, so it stops when there are no sizes left. The nodes after that are still attached, because the last block's first node was linked to `end`.

<figure data-figure="sizes-run-out"></figure>

### Why it is correct

At the start of each round, everything up to `prev` is finished, and everything after it is untouched. A round reverses the next block and moves `prev` to that block's end. So both facts hold again for the next round.

The loop stops when the sizes or the nodes run out. Either way, any nodes after `prev` are ones no size asks for.

### The near miss

It is tempting to reverse a block only when its full size fits. The picture below shows what that does to a short last block. The test `short-tail-trap` catches it too.

<figure data-figure="skip-short"></figure>

### Cost

Each node is counted once and turned at most once. Once the nodes run out, the loop stops, and the sizes left over are not walked. So the time is O(n). The array was just as fast. What we save is memory: a few markers and a counter are all we keep, so the extra space is O(1).
