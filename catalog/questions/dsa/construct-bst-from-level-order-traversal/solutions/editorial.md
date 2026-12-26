## Fill slots in level order

The list gives every value, but it doesn't say where a child is missing. So we can't tell from a value's place in the list which node it hangs under.

### Insert each value from the root

The plain way is to add the values one at a time. Start each one at the root, go left if it is smaller and right if it is larger, and stop at the first empty place. This builds the right tree, because a parent is always listed before its children.

The cost is the walk down. When the tree is one long chain, each value passes all the values before it. With 100,000 values that is about 5 billion comparisons, which is O(n²).

Sorting the list would also return the right answer, in O(n log n) time. But the task is to rebuild the tree, and the list's order lets us do that in one pass.

### Go to the slots, not the root

Turn the search around. Keep the places where a node may still go, and call each one a slot. A slot has a range: every value inside it must be above the low end and below the high end.

A node placed in a slot cuts its range in two. The left half goes to its left slot, the right half to its right slot. So a range carries the limits from every node above, not only from the parent.

New slots join the back of a queue, a waiting list where the first in is the first out. The queue then holds the slots in level order, the same order as the list. So each value only has to try the front slot.

The picture below places `[5, 3, 8, 6]`. Watch 6: two slots refuse it before one takes it.

<figure data-figure="fill-slots"></figure>

### Why a slot that refuses is empty

Suppose the front slot did hold a node. Slots behind it come later in level order, so its node would be the next one listed. That is the value in our hand. If the value is outside the range, there is no such node, and we can drop the slot for good.

The value never lands in a wrong slot either. The ranges don't overlap, so it fits only one.

### Two near-misses

One is to check a value only against its parent. The picture below runs that on the same list, the `parent-only-trap` test.

<figure data-figure="parent-check"></figure>

The other is to place children by index, as a heap does: the children of index `i` at `2i + 1` and `2i + 2`. That works only when no child is missing before the end. On the `heap-trap` test, `[2, 1, 3, 4]`, it puts 4 under 1.

### Read the values

In a search tree, everything left of a node is smaller and everything right is larger. So an inorder walk gives sorted order: the left side, the node, then the right side.

<figure data-figure="read-back"></figure>

A tree can be one chain of 100,000 nodes, and recursion that deep can overflow the call stack. So the walk keeps its own stack.

### Cost

Each of the n values takes one slot and opens two. With the root's slot, that makes 2n + 1 slots, and each is tried at most once. The walk visits each node once. So this is O(n) time, and O(n) space for the tree, the queue and the stack.
