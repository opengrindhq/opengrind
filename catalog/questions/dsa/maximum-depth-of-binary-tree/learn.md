## Pattern

A tree's depth is set by its longest branch. So the walk has to reach every branch, and it helps to take a whole level at a time.

## Key insight

A level exists only if some chain from the root reaches that far. So the depth is the number of levels, and counting them one at a time gives the answer.

## Questions that lead there

1. Show `question`. What does the depth count here, and which chain is the longest?
2. Suppose you walk down one path and stop at the first leaf. Is that leaf the deepest one? Does following only left children do any better?
3. In the tree `1, 2, 3, 4, 5, 6, 7`, how many nodes are there, and how many levels?
4. What has to be true for a level to exist? So what could you count?
5. You hold the nodes of one level. How do you get the next level from them?
6. Show `levels`, then step through it. What is in the list when the walk stops?

## Traps

- **Stopping at the first leaf.** Ask whether a leaf on the left must be the deepest. Let them run `left-short-right-deep`.
- **Following one side only.** Ask where the deepest node could be. Let them run `right-chain`.
- **Counting nodes.** Ask whether a full tree of seven nodes has seven levels. Let them run `balanced-seven`.
- **Empty trees.** Ask what the answer is for no nodes. Let them run `empty-tree`.

## Prerequisites

- Binary trees: a node, its left and right children, and a leaf.
- A list used as a queue, so one level can be replaced by the next.
