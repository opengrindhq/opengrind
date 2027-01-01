## Pattern

Count a range of rows from its two ends, instead of visiting what is inside it.

## Key insight

Once the row is chosen, the column must be `q - i`. So each row gives one cell or none, and the rows that give one are an unbroken range.

## Questions that lead there

1. Show `question`. Which cells show 4, and how many are there?
2. In row 1, which column makes the sum `q`? Could a second column in that row work too?
3. When does a row give no cell at all? Show `every-row`, then step through it.
4. How long would that take with 10¹⁵ rows?
5. Go one row down. Where does the matching cell move? Show `far-rows` at its start.
6. So where can the failing rows be: top, bottom or middle?
7. Columns stop at `n`. What is the first row that works? Step `far-rows` once.
8. Columns start at 1. What is the last row that works? Step it once more.
9. How many rows are there from `low` to `high`, both included? Step to the end.
10. What changes when `q` is small? Show `near-rows`, then step through it.

## Traps

- **Forgetting the first row that works.** Returning `min(n, q - 1)` counts top rows whose column is past n. Ask: "With `n = 3` and `q = 5`, which column does row 1 need?" Let them run `past-the-edge`.
- **Leaving out the plus one.** `high - low` misses one end. Let them run `one-cell`, where it returns 0.
- **Forgetting that the last row stops at n.** Using `q - 1` as the last row counts rows below the grid. Let them run `bottom-corner`.
- **Looping over the rows.** It is correct but never finishes in time. Let them run `huge-diagonal`.

## Prerequisites

- Rows and columns of a grid, numbered from 1.
- Solving `i + j = q` for `j`.
- Counting the whole numbers between two ends.
