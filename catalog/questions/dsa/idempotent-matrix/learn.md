## Pattern

Matrix product, with its terms taken in a better order: build each row of the product from whole rows of the matrix, and compare it as soon as it is finished.

## Key insight

The number in row `i` and column `k` only ever multiplies row `k`. So a 0 there rules out a whole row of terms with one check, and any other number adds its whole row of terms to row `i` of the product.

## Questions that lead there

1. Show `question`. Which row and which column make the tinted entry, and what are the terms?
2. How would you check the whole matrix with no cleverness? Show `every-entry`, then step through it.
3. When may you stop early? Which kind of matrix gets no help from that?
4. At the last step of `every-entry`, how many of the terms could have changed a sum? What do the others have in common?
5. Take one number of the left copy, in column `k`. Which numbers of the right copy does it ever multiply? Show `one-row`, then step through it.
6. If that number is 0, how many terms can you rule out with one check?
7. When is a row of the product finished, and what do you do with it? Show `whole-rows`, then step through it.
8. Would it be enough to compare only the entries on the diagonal? Show `diagonal`, then step through it.
9. How much work is left if no number is 0 and the matrix passes?

## Traps

- **Stopping the row at the first 0.** Ask: "What happens to the numbers after it?" Let them run `zero-first-trap`: the 1 after a 0 is lost, and true comes out false.
- **Comparing only the diagonal.** Ask which entries of the product were compared. Let them run `nilpotent-trap`.
- **Comparing only the first row.** Ask what the first row says about the others. Let them run `first-row-trap`.
- **Comparing the running row before it is finished.** Ask which left numbers still have terms to add. Let them run `example-3`: after its first number the row is still 0, 0, and true comes out false.

## Prerequisites

- Matrix multiplication: an entry is a row times a column.
- Nested loops over the rows and columns of a grid.
