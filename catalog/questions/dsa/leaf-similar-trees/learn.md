## Pattern

Reduce each tree to a list of values that matters for the question, then compare the two lists.

## Key insight

Only the leaves decide the answer. Read them from left to right and the order is fixed by the tree, so two plain lists can be compared directly.

## Questions that lead there

1. If you ignored the inner nodes, what would each tree leave behind?
2. How do you know a node is a leaf?
3. Does the order of the leaves matter, or only which leaves there are?
4. If two trees have the same number of leaves, have you shown they match?
5. How can a walk give you the leaves in left-to-right order?

## Traps

- **Comparing only the number of leaves.** Ask: "Do the counts say what the leaves are?" Let them run `count-only-trap`.
- **Comparing every node.** Ask whether the inner nodes change the leaves. Let them run `same-leaves-other-roots`.
- **Reversing the order.** Pushing the left child first gives the leaves from right to left. Let them run `leaves-swapped`.

## Prerequisites

- Binary trees: children, leaves, and the left and right sides.
- Depth-first walks with a stack or recursion.
- Comparing two lists for equality.
