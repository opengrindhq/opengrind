## Pattern

Matrix product with an early exit: build the square one row at a time and stop as soon as a row disagrees.

## Key insight

Each row of the product depends only on the matrix, so one row can be checked on its own. A mismatch in any row already proves the matrix is not idempotent. Zero entries add nothing to a sum, so they can be skipped.

## Questions that lead there

1. What goes into one entry of the product?
2. How many multiplications does the full product take for N rows?
3. If one row of the product already differs from the matrix, do you need the rest?
4. Which terms in a row's sum are zero?

## Traps

- **Stopping at the first zero.** Ask: what happens to the terms after a zero? Let them run `zero-first-trap`.
- **Checking only the diagonal.** Ask which entries of the product you compared. Let them run `nilpotent-trap`.
- **Checking only the first row.** Ask what happens to the other rows. Let them run `first-row-trap`.

## Prerequisites

- Matrix multiplication: each entry is a row times a column.
- Basic loops over two-dimensional lists.
