## Walk to the middle each time

Take the middle node of the list, make its value the root, and build the left tree from the nodes before it and the right tree from the nodes after it, the same way. Finding the middle means walking the current part of the list with a slow and a fast pointer, so the walk is repeated at every level of the tree. Each level touches every node once, and there are about log n levels, so the time is O(n log n) and the space is O(log n) for the recursion.

## Build in order, consuming the list

The list is already in order, so the tree's in-order walk must visit the values in list order. So the tree can be built left to right: each value taken from the list goes into the next node the in-order walk reaches.

First count the nodes, `size`. Then build a tree of `count` nodes this way. Build the left part with `count // 2` nodes, which takes the first values. Then the next list value is the root. Advance the list past it, and build the right part with the remaining `count - count // 2 - 1` nodes. Each part is split as evenly as possible, so the two sides never differ by more than one level.

Walk through the list `[-5, -1, 0, 6]`, which has 4 values.

- Build 4 nodes: the left part gets `4 // 2 = 2` nodes.
- Build 2 nodes: the left part gets 1 node, which is `-5`. Its root is `-1`, and the right part gets `2 - 1 - 1 = 0` nodes. So `-1` has `-5` on its left.
- Back at the top, the next value is `0`, the root. The list is now at `6`.
- The right part gets `4 - 2 - 1 = 1` node, which is `6`.

The result has `0` at the root, `-1` on its left with `-5` under it, and `6` on its right. Each node is taken once from the list, so the time is O(n), and the recursion is only as deep as the tree, O(log n). The count pass and the build pass are each a single walk of the list.
