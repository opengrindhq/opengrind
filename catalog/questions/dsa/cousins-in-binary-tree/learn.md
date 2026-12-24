## Pattern

Walk a tree once from the root, handing facts down to each child, then compare what was written down for two nodes.

## Key insight

A node can't look up, but its parent can tell it everything. Stepping down to a child, we already know the child's parent and its depth. So one walk gets both facts for both nodes.

## Questions that lead there

1. Show `question`. What two things must be true for x and y to be cousins?
2. What if we compare only the depths? Show `depth-only`, then step through it. Which pair fools it?
3. What if we compare only the parents? Show `parents-only`, then step through it. What did it miss?
4. So we need a node's depth and its parent. Can a node find those out by itself?
5. You are on a node, about to step to its child. What do you already know about that child?
6. What do you hand the root, which has nothing above it?
7. When do you write something down? Show `one-walk`, then step through it.
8. The walk has found x. Can it stop there?
9. The notes are full. What two comparisons give the answer?

## Traps

- **Taking siblings for cousins.** Ask what x and y share when they hang under one node. Let them run `deep-siblings`.
- **Checking only that the parents differ.** Ask whether a node can be a cousin of one a step higher. Let them run `uneven-depths`.
- **Asking for a shared grandparent, as in a family.** Ask what the question says about the parents' own parents. Let them run `far-cousins`.

## Prerequisites

- Recursion over a binary tree, with left and right children.
- Passing a value down into a recursive call.
