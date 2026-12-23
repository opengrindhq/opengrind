## Pattern

Divide and conquer: build the four quarters of a block first, then decide the block from what they became.

## Key insight

A block holds one value exactly when its four quarters are all leaves with that same value. So once the quarters are built, nobody needs to read the cells again.

## Questions that lead there

1. Show `question`. Why is the top-left block one leaf, while the bottom-left block has four children?
2. How would you check that a block is a leaf, in the simplest way? Show `scan`, then step through it.
3. Look at the three levels at the end. Which cells were read more than once?
4. How many levels does a 64 by 64 grid have? How many reads could that be?
5. Suppose someone has already built the four quarters of a block. What do you need to ask each of them?
6. If all four are leaves holding 1, what is the block? Show `combine` at the start, then its first step.
7. What if the four leaves hold different values? What if one of them is not a leaf? Step through the rest.
8. Which block has no quarters? What should it return?

## Traps

- **Checking only the corners.** Ask whether two matching corners say anything about the cells between them. Let them run `corner-check-trap`.
- **Comparing values without checking for leaves.** A node with children has a value too, and it means nothing. Let them run `all-mixed-quarters`.
- **Splitting a small uniform block.** Ask what a block of four equal cells should become. Let them run `two-by-two-same`.
- **Forgetting the single cell.** Ask what a one by one block returns, and what happens if the code tries to split it. Let them run `one-cell-zero`.

## Prerequisites

- Recursion, and trusting what a smaller call returns.
- A tree whose nodes either hold a value or have children.
- Reading a block of a grid from its top-left cell and its size.
