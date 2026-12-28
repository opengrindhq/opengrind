## Pattern

Greedy choice on column heights: turn each row into a list of heights, sort it from tallest to shortest, and measure one block for each width.

## Key insight

The columns can move, so any set of them can stand side by side. A block is as tall as its shortest column. So for each width, the tallest columns are the best choice, and sorting the heights lists them in that order.

## Questions that lead there

1. Show `question`. What may you move, and what must stay as it is?
2. How would you find the best block with no cleverness at all? How many orders do 10 columns have?
3. Fix the bottom row of the block. How tall can it be over one column?
4. You move down one row. How do you update each column's height without counting again? Show `floors`, then step through it.
5. Does moving a column change its height?
6. You pick 3 columns for a block. Which of them decides how tall it is?
7. So which 3 columns would you pick, if they can all be moved together?
8. How do you get that choice for every width at once? Show `tallest-first`, then step through it.
9. On one floor, is the best block always the tallest one, or the widest one?
10. Two rows may line up the columns in different orders. Why is that allowed?

## Traps

- **Counting a short column as a tall one.** Ask: "Can every column with a 1 in this row reach the tallest height?" Let them run `tall-and-short-trap`, then show the picture named short-column.
- **Sorting the heights themselves.** Ask: "Which column does each height belong to when the next row arrives?" Let them run `example-2`.
- **Sorting from shortest to tallest.** Ask: "Do the first two columns both reach the second height?" Let them run `tall-and-short-trap`.
- **Keeping a height across a 0.** Ask: "Do the 1s above a gap still reach this row?" Let them run `tall-column-gaps`.
- **Forgetting that columns can move.** Ask: "Must the columns be neighbours in the grid you were given?" Let them run `example-4`.

## Prerequisites

- Reading a grid row by row.
- Sorting a list from largest to smallest.
- The area of a rectangle as rows times columns.
