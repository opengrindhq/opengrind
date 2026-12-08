## Pattern

Fill a grid one cell at a time. Each cell takes as much as its row and its column still allow.

## Key insight

A cell is capped by what is left in its row and in its column. Taking the largest allowed amount finishes one of them, and that line never needs another cell. Since the row totals and the column totals add up to the same number, the fill can't run out of cells before the totals are used up.

## Questions that lead there

1. How many cells does the matrix have, and how many of them can you choose freely?
2. For the top-left cell, what caps its value?
3. After you fill that cell, what is left in its row and in its column?
4. If the cell took less than the cap, what would it leave unfinished?
5. Why does it matter that the row totals and the column totals add up to the same number?

## Traps

- **Forgetting the column.** Ask what happens to a column's total when you fill a cell in it. Let them run `column-trap`.
- **Filling only the diagonal.** Ask what is left in a row after its diagonal cell is filled. Let them run `diagonal-trap`.

## Prerequisites

- Two-dimensional lists, and filling them in order.
- The idea of a cap: taking the smallest of several limits.
- Why a sum over rows and a sum over columns must agree.
