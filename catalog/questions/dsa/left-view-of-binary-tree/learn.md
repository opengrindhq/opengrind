## Pattern

Visit every node of a tree, and keep one answer for each level. The answer for a level is decided by which node you meet first on it, when you walk the tree in a chosen order.

## Key insight

From the left edge, each level shows exactly one node: its leftmost one. If you finish the left side of the tree before the right side, the first node you meet on a level is that leftmost node. You can record it at once and ignore the rest of that level.

## Questions that lead there

1. From the left edge, which node do you see on the top level? On the level below it?
2. When a level has several nodes, how do you tell which one is furthest left?
3. As you walk, how do you know which level a node sits on?
4. If you walk the right side first, which node do you record on each level? Is that the one you need?
5. What happens on a level where the left child is missing but a right child exists?
6. Do you need to visit any node more than once?

## Traps

- **Walking the right side first.** Ask: "On the bottom level, which node do you record if you go right first?" Let them run `shallow-left-leaf`.
- **Following only the left children.** Ask: "What do you see on the second level when the root has no left child?" Let them run `right-only-pair`.
- **Adding missing children to the next level.** Ask: "If a missing child takes up a place in a level, what does the first entry of that level become?" Let them run `left-missing-then-split`.

## Prerequisites

- Recursive walks over a binary tree, with a depth counter.
- Breadth-first walks, level by level, with a queue or a list.
- Reading a tree written as a level-order list with `null` gaps.
