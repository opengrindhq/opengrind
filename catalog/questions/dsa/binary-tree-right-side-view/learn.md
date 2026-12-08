## Pattern

Visit every node of a tree once, and keep one answer for each level. The answer for a level depends on which node you meet first, or last, along that level.

## Key insight

From the right, each level shows exactly one node: the rightmost one on that level. If you walk the right side of the tree before the left side, the first node you meet on a level is that rightmost node.

## Questions that lead there

1. From the right, which node is visible on the top level? On the next level down?
2. If a level has two nodes, which one is the rightmost?
3. What is the easiest way to know which level a node is on as you walk?
4. If you visit the left side first, which node do you record on each level? Is that the one you want?
5. What happens on a level where the right side has no node?
6. Do you need to visit each node more than once?

## Traps

- **Taking the left side.** Ask: "Which side of the tree do you see from the right?" Let them run `left-view`.
- **Following only the right branch.** Ask: "What happens on a level where the right child is missing but a left branch goes deeper?" Let them run `left-leaning`.
- **Following the right child when there is one, otherwise the left, as a single path.** Ask: "What if the right child is a leaf but its left sibling has children?" Let them run `short-right-branch`.

## Prerequisites

- Recursive walks over a binary tree, with a depth counter.
- Breadth-first walks, level by level, with a queue.
- Reading a tree written as a level-order list with `null` gaps.
