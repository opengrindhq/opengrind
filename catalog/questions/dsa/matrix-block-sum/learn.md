## Pattern

2D prefix sums: store the total from the grid's top-left corner to every cell once, then answer each block with four lookups.

## Key insight

The stored total that ends at a block's last cell holds the block, the strip above it and the strip to its left. Both strips are stored totals too, so take them away. Their shared corner has then gone twice, so add it back once. That is four lookups, however large `k` is.

## Questions that lead there

1. Show `question`. Which cells are in the green cell's block, and where does the block stop?
2. What is the plainest way to fill the new grid? Show `every-block`, then step through it. Which cells were in the last block too?
3. How many cells can one block hold, and what does that cost for the whole grid?
4. Look at one row of a block. What could each row store, so its part takes one subtraction? Show `row-parts`, then step through it.
5. A tall block still needs one subtraction for each row. What could you store to handle all its rows at once?
6. Suppose each entry holds the total of everything above and to the left of one place. How would you get a new total from the ones already stored? Show `build`, then step through it. Why is the pink part taken away?
7. Why does `table` have an extra row and an extra column of zeros?
8. Now take a block that starts in the top-left corner. Which entry holds it? Show `four-totals` and step through the first two cells.
9. What else does the green entry hold when the block starts further right, or further down? Step on.
10. In the last step both strips are there. Which cell went twice, and how do you put that right?
11. What do filling `table` and one block cost now? Does `k` matter?

## Traps

- **Forgetting the shared corner.** Ask: "Which cells did you take away twice?" Let them run `corner-heavy`.
- **Stopping one short.** Ask: "Is the last row of the block in your sum?" Let them run `small-square-trap`.
- **Cutting rows off with the number of columns.** Ask: "Which size limits the rows?" Let them run `tall-six-by-two`.
- **Not cutting the block off at all.** Ask: "What is the first row of the block for the top-left cell?" Let them run `k-past-the-edges`.
- **Cutting off only the top and left.** Ask: "Where does the block of the bottom-right cell end?" Let them run `all-equal-grid`.

## Prerequisites

- Grids as lists of rows, and nested loops over them.
- Running totals over one list, and a range as one total minus another.
- Keeping an index inside a range with `min` and `max`.
