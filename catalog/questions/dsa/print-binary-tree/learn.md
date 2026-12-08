## Pattern

Lay the tree out from the root. A walk down the tree carries a position with each node, and the spacing between children shrinks by half at each level.

## Key insight

The spacing depends on the whole tree's height, not on a branch's own height. Once the height is known, every child's cell follows from its parent's cell.

## Questions that lead there

1. How many rows does the grid need? How do you measure the height of a tree, and what is the height of a single node?
2. How many columns does the grid need? What happens to that count as the height grows?
3. Where does the root sit? Give it a row and a column.
4. How far is a child from its parent? Does that distance change from one row to the next?
5. If one branch is short, does its root still get the same spacing from its parent?
6. How could you pass each node its row, column and spacing as you walk down the tree?

## Traps

- **Counting levels instead of edges.** Ask: "How many rows does a single node need?" Let them run `min-single`.
- **Spacing from the branch's own height.** Ask: "Does a short branch change where its children land?" Let them run `shallow-branch`.

## Prerequisites

- Binary trees, and how a level-order list describes one.
- A walk over a tree that passes extra values down to each child.
