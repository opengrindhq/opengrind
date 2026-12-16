## Pattern

A tree's depth is set by its longest branch. So the walk has to reach every branch, and it helps to take a whole level at a time.

## Key insight

A child is always one level below its parent, so a chain takes one node from each level it reaches. The longest chain reaches the lowest level. So the depth is the number of levels, and counting them one at a time gives the answer.

## Questions that lead there

1. Show `question`. What does the depth count here, and which chain is the longest?
2. Suppose you follow only left children and count the nodes. Does that find the longest chain? Show `left-only`, then step through it. Which nodes did it never look at?
3. Suppose you stop at the first leaf instead. Is that leaf the deepest one?
4. In the tree `1, 2, 3, 4, 5, 6, 7`, how many nodes are there, and how many levels?
5. Show `one-per-level`, first the tree, then its levels. How many nodes can a chain take from one level? Add the chain. So what could you count?
6. You hold the nodes of one level. How do you get the next level from them?
7. Show `levels`, then step through it. Node 6 has no child, so why does the walk go on? What is in the list when it stops?

## Traps

- **Stopping at the first leaf.** Ask whether a leaf on the left must be the deepest. Let them run `left-short-right-deep`.
- **Following one side only.** Ask where the deepest node could be. Let them run `right-chain`.
- **Counting nodes.** Ask whether a full tree of seven nodes has seven levels. Let them run `balanced-seven`.
- **Empty trees.** Ask what the answer is for no nodes. Let them run `empty-tree`.

## Prerequisites

- Binary trees: a node, its left and right children, and a leaf.
- A list used as a queue, so one level can be replaced by the next.
