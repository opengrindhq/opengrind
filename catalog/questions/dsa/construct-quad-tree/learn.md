## Pattern

Build a tree from the bottom up: each block's answer comes from the answers for its four quarters.

## Key insight

A block is uniform exactly when its four quarters are all leaves with one shared value. So a block's answer can be built from its quarters, without scanning its cells again.

## Questions that lead there

1. What makes a block a leaf? How would you check that for one block?
2. If you check every block by scanning its cells, how many cells does each level of the tree read?
3. When is a block uniform? Can you tell from its four quarters alone?
4. If you build the quarters first, what do you need to know about each of them?
5. What should the parent return when its four quarters match, and what when they do not?

## Traps

- **Checking only the corners.** Ask whether two corner cells tell you what the rest of the block holds. Let them run `corner-check-trap`.
- **Splitting a small uniform block.** Ask what a block of four equal cells should become. Let them run `two-by-two-same`.
- **Forgetting the single cell.** Ask what a one by one block should return, and whether it has anything to split into. Let them run `one-cell-zero`.

## Prerequisites

- Recursion on the halves of a square.
- A tree whose nodes either hold a value (a leaf) or have children.
