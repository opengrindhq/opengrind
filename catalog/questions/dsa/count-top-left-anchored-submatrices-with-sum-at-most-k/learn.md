## Pattern

2D prefix sums: the total from the top-left corner to each cell, built row by row with one running total for each column.

## Key insight

The rectangle that ends at a cell is the rectangle that ends one row higher, plus the current row up to that cell. The first total is already known, and the second grows by one cell at a time.

## Questions that lead there

1. Show `question`. Which cell does every rectangle include? What is enough to name one rectangle?
2. So how many rectangles does a grid of `m` rows and `n` columns have?
3. What is the plainest way to count them? Show `from-scratch`, then step through it. Which cells are added again and again?
4. About how many additions is that for a grid of 1000 by 1000?
5. Cover the last row of a rectangle. What is left, and have we seen its total before?
6. What is still missing from the new total? How can that piece grow as you walk right along the row?
7. Show `add-one-row`, then step through it. Before each step, ask for the orange sum, the blue total and the new total.
8. Which old totals does the next row need? How many boxes is that?
9. What do the boxes hold before the first row, and why is that right?
10. A total comes out exactly equal to `k`. Does it count?

## Traps

- **Comparing with `<`.** A total equal to the limit counts. Let them run `equal-sum-trap`.
- **Not starting the running sum again on each row.** Ask which cells the orange piece covers at the start of a new row. Let them run `tall-thin`.
- **Adding only the cell to its column's box.** Ask what the box then holds: one column, or the whole rectangle? Let them run `example-1`.
- **Counting each row on its own.** The rows above belong to the rectangle too. Let them run `one-column-falling`.

## Prerequisites

- Walking a grid with two nested loops.
- A running sum over a list.
