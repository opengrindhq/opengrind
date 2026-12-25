## Pattern

Bottom-up pass over a tree (tree DP): settle the children first, and let each node hand its parent one number.

## Key insight

Every path has one highest node, and goes down from it on at most two sides. So the best path through a node is its two longest usable child chains plus itself. The parent gets only the longer side, plus the node.

## Questions that lead there

1. Show `question`. Which edge can no valid path use, and why?
2. How would you find the longest path with no cleverness at all? Show `every-start`, then step through it.
3. What does each new start walk again? How many steps could that be for 100,000 nodes?
4. Show `highest-node` up to the longest path. Which node on it is nearest the root?
5. Show the highest node. In which directions can the path go from there, and on how many sides?
6. Node 3 has a third child. Why can't the path take it too? Now show the last part.
7. What one number should a child tell its parent? When is it no use to the parent?
8. A node joins two sides for its own path. Can it hand that whole length up?
9. So in what order must the nodes be settled, and how could you get that order? Show `settle`, then step through it.

## Traps

- **Only looking at paths that start at the root.** Ask: "Can both ends of the path lie below the root?" Let them run `star-branch`.
- **Ignoring the letters.** Ask: "Does the path you found have two equal neighbours?" Let them run `letter-clash`.
- **Joining a child's chain without checking its letter.** Ask: "The root and this child hold the same letter. Can its chain join here?" Let them run `same-letter-branch`.
- **Handing both sides up to the parent.** Ask them to draw the path the parent then builds. Does it fork? Let them run `caterpillar`.
- **Going by node number, not by a parent-first order read backwards.** Ask whether a parent always has the smaller number. Let them run `example-4`.
- **Counting edges.** Ask whether the length counts nodes or the lines between them. Let them run `zigzag-six`.

## Prerequisites

- A tree given by each node's parent, and how to list each node's children from it.
- Breadth-first order, which reaches every parent before its children.
