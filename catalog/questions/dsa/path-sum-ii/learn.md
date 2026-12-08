## Pattern

Walk the tree once and carry the values of the current path with you. Each leaf is a candidate, and you only copy the path when it is an answer.

## Key insight

A path to any node is exactly the list you hold while you are inside that node. If you add the value when you go down and remove it when you come back up, one walk covers every root-to-leaf path. Only leaves can end an answer, so the total is checked there and nowhere else.

## Questions that lead there

1. Which nodes can end a path that counts? Look at the statement again.
2. Take a tree whose root hits the target but has a child. Is that an answer?
3. How would you rebuild the path to one leaf? What does that cost for every leaf?
4. When you finish a whole side of the tree, what should the list look like?
5. If you keep one list while you walk, what happens to it when you move to the other side?
6. What must you copy before you store an answer, and why?

## Traps

- **Counting a path at an inner node.** Ask: "Does the path stop at a leaf?" Let them run `inner-hit-trap`.
- **Stopping after the first answer.** Ask: "What if two leaves both match?" Let them run `two-answers`.

## Prerequisites

- Binary trees and the level-order way of writing them down.
- Walking a tree with an explicit stack instead of recursion.
