## Collect the leaves of each tree

Two trees can have different shapes and still have the same leaves. So we can't lay one tree over the other and compare node by node.

Start by asking what the answer depends on. It depends on the leaves and their order, and on nothing else. So turn each tree into a plain list of its leaf values, from left to right. Two lists are easy to compare.

The work is in getting that order right, because leaves can sit at different depths. A leaf on the left may be far below a leaf on the right, and it must still come first. So finish the whole left side of a node before you touch its right side. This is depth-first search.

Something must remember the right sides while we work on the left. A stack does, because the last thing put on it is the first one taken off. Start with the root on the stack, then repeat until the stack is empty:

- Take the top node.
- If it has no children, it is a leaf. Add its value to the list.
- Otherwise skip its value. Push its right child, then its left child, leaving out one that is missing.

The left child lands on top, so its whole side is walked first. The picture below does this for both trees of the fourth example. Watch 8 in the first tree: it goes on the stack first and comes off last.

<figure data-figure="leaf-walk"></figure>

The second tree has a node with one child, 7. It is not a leaf, so its value stays out of the list. A leaf test that asks only about the right child would write 7 down.

### Why the order is right

The stack always holds the parts of the tree not walked yet, with the leftmost on top. Taking a node with children puts its left side and its right side in its place, in that order. So when a leaf comes off, every leaf to its left is already written and every leaf to its right is still waiting.

Every node comes off the stack once. So no leaf is missed, and none is written twice.

### The trap

Walking level by level, with a queue, also reaches every leaf. But it reaches them in order of depth. The picture below tries it on `[5, 2, 8, 1]` and `[6, 1, 8]`, which both have the leaves 1, 8.

<figure data-figure="by-level"></figure>

In the first tree, 8 sits one level above 1, so it is written first. The lists differ and the walk returns `false`, but the answer is `true`.

Counting the leaves is not enough either. In the second example both trees have three leaves, with the values 1, 3 and 6. But their order differs, so the answer is `false`.

### Cost

Let the trees have `n1` and `n2` nodes. Each node goes on the stack once and comes off once, and comparing the lists takes one pass. So the time is O(n1 + n2).

The two lists hold every leaf, and about half the nodes can be leaves. So the space is O(n1 + n2). The stack itself is small: it holds at most one waiting node for each level, plus the next one to take.
