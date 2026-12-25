You are given `level_order`, the values of a binary search tree in level order: row by row from the top, each row from left to right. A missing child leaves no entry, so the list has exactly one value per node.

In a binary search tree, every value on a node's left side is smaller than the node's value. Every value on its right side is larger.

Rebuild the tree. Then read it in order: a node's left side, then the node, then its right side. Return the values in that order, which is sorted order. The tests check only the list you return, not the tree.

<figure data-figure="question"></figure>

The list always comes from a real binary search tree. No value repeats, and the list is never empty.

## Constraints

- `1 <= level_order.length <= 10^5`
- `0 <= level_order[i] <= 10^5`
- All values are distinct.
- The list is always the level-order traversal of a valid binary search tree.
