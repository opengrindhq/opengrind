## Pattern

A depth-first walk that carries a position. Measure the tree first, then hand each child its row and column on the way down.

## Key insight

Each side of a node owns half of the columns left, and a child stands in the middle of its half. So the step halves with every row. It depends on the whole tree's height and the row, never on the height of one branch.

## Questions that lead there

1. Show `question`. How many rows does this tree need, and what decides that?
2. What if every child sat one column from its parent? Show `one-column`, then step through it. Which two nodes meet, and why?
3. How many columns does a leaf in the last row need? And a node just above it, with room for two children?
4. So how many columns does the whole tree need, and where does the root stand?
5. Show `halves` at the start, then its first step. Which columns belong to the left side of the root? Where in them does the left child go?
6. Step on to the next row. How does the step change, and why?
7. What does each call need to know to place its node and its children?
8. Two nodes are in the same row, one with fewer children than the other. Do they take the same step? Compare the two nodes under the root in `halves`.

## Traps

- **Counting levels instead of edges.** Ask: "How many rows does a single node need?" Let them run `min-single`.
- **Putting the root one column too far right.** Ask: "The columns start at 0. Which one is the middle of three?" Let them run `lone-right`.
- **Moving every child by one column.** Ask: "Where do left then right, and right then left, end up?" Let them run `balanced-seven`.
- **Taking the step from the branch's own height.** Ask: "Does a short branch change where its children land?" Let them run `shallow-branch`.

## Prerequisites

- Binary trees, and finding the height of one.
- A walk over a tree that passes extra values down to each child.
