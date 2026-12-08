## Pattern

Build a table of running totals once, then answer each rectangle query with a few lookups.

## Key insight

The sum of any rectangle is the sum of the rectangle from the top-left corner to its bottom-right corner, minus the two strips beside it, plus the corner that was taken away twice. With a table of those top-left sums, every block is four lookups, however large the block is.

## Questions that lead there

1. For one cell, which cells are in its block, and which of those are outside the grid?
2. How many times does a value get added when you compute every block from scratch?
3. If you had the sum of every rectangle starting at the top-left corner, what would you subtract to leave one block?
4. Which part gets subtracted twice, and what does that tell you to add back?
5. How do you keep the corners of a block inside the grid?

## Traps

- **Cutting the block short.** Ask: "Does the block include the last row and column?" Let them run `small-square-trap`.
- **Clipping rows with the column count.** Ask: "Which size limits the rows?" Let them run `tall-six-by-two`.
- **Forgetting to clip at all.** Ask: "What is the block for a cell in the top-left corner?" Let them run `k-past-the-edges`.
- **Clipping only the top and left.** Ask: "What is the block for a cell in the bottom-right corner?" Let them run `all-equal-grid`.

## Prerequisites

- Arrays and nested loops.
- One-dimensional prefix sums.
- Counting a value twice when two regions overlap.
