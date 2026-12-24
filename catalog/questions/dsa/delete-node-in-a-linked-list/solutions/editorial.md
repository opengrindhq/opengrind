## Shift the values, then cut the tail

Removing a node usually means changing the link into it. That link belongs to the node before. Here we can't reach that node, because links only go forward.

So the given node has to stay in the list. What we can change is the value it holds, and everything after it.

Think of removing an item from an array: each later item moves one place toward the front. Do the same here. Copy the next value into the given node, move on one node, and repeat. After the last copy, the final node is a spare, so cut it off.

The picture below removes 8 from the fourth example. Watch which value is there twice after each copy.

<figure data-figure="shift"></figure>

The result is right, because every later value is copied once, in order. But it writes to every node from the given one up to the last but one. That is O(n) time for a list of `n` nodes, and O(1) space.

## Copy the next node into this one

Look at the picture again, right after the first copy. The 8 is already gone. The only thing wrong is that 1 is there twice.

The second 1 sits in the node after ours. We hold the link into that node. So we can cut it out right away, in the usual way, and leave the rest of the list alone.

That is the whole solution: copy the next node's value into the given node, then link the given node past the next one. The picture below runs it on the same list.

<figure data-figure="copy-one"></figure>

Shifting wrote three values. Here one copy is enough.

### Why it's correct

The given node now holds the next value, and its link leads to the node after that. Read from the first node, the list has every value but the removed one, in the same order. The nodes before the given one never changed. That also covers the first node: the caller still holds it, and it now shows the second value.

The order matters. The code keeps the next node in `following` before it changes anything. Suppose you change the link first and then read `node.next.val`. You get the value one node too far. On `[5, -2, 8, 11, 0, 4]`, removing 8 that way gives `[5, -2, 0, 0, 4]`: the 11 is lost.

### When the next node is the last

It is tempting to treat this case on its own and just cut the last node off. On `[3, 8, 6, 2]`, removing 6 that way gives `[3, 8, 6]`. The 2 is lost and the 6 is still there.

No special case is needed. The picture below shows the second example, where one node follows the given one.

<figure data-figure="near-end"></figure>

The given node can't itself be the last one. It would have no next value to take, and the node before it would still link to it. That is why the question rules it out.

### Cost

There is one copy and one link change, however long the list is. That is O(1) time and O(1) space.
