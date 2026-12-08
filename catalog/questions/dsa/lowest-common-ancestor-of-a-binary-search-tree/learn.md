## Pattern

Walk down from the root, and let the order of the values choose the branch.

## Key insight

In a binary search tree, if both targets are smaller than a node, both lie in its left subtree. If both are larger, both lie in its right subtree. The first node where that stops being true is the lowest common ancestor.

## Questions that lead there

1. How would you find the answer if the tree were not a search tree? What would that cost?
2. For a node, what does it mean that both targets are smaller than it?
3. Then which subtree must contain both targets?
4. At which node do the two targets stop being on the same side?
5. Can the answer be one of the two targets? What does the walk look like then?
6. How many steps can the walk take at most?

## Traps

- **Stopping only when the targets split.** Ask: "If one target is the ancestor of the other, where does your walk stop?" Let them run `ancestor-is-answer`.
- **Returning the node above.** Ask: "Is the node where the walk stops the node you return?" Let them run `answer-below-root`.

## Prerequisites

- Binary search trees and their ordering rule.
- Trees stored in level order, with gaps for missing children.
