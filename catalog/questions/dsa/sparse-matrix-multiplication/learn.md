## Pattern

Sparse matrix work: list the nonzero entries of each row once, then form only the products that can change the answer.

## Key insight

A number in column `x` of the first matrix only ever multiplies row `x` of the second. So a zero there rules out a whole row of products at once, and any other number needs only what isn't zero in that row.

## Questions that lead there

1. Show `question`. Which row and which column make the tinted cell, and what are the products?
2. How would you fill the whole answer with no cleverness? Show `every-product`, then step through it.
3. At the last step, how many of the products changed the answer? What do all the others have in common?
4. Take one number of `mat1`, in row `i` and column `x`. Which numbers of `mat2` does it ever multiply?
5. If that number is zero, how many products can you rule out with one check?
6. If it isn't zero, which numbers in that row of `mat2` still matter? How could you have them ready?
7. What must you keep beside each number, and why? Show `keep`, then step through it.
8. Which cell of the answer does each product go to? Show `walk`, then step through it.
9. A product arrives at a cell that already holds 10. What do you do?
10. How much work is left if nothing is zero?

## Traps

- **Overwriting a cell instead of adding to it.** Ask: "How many products can land in one cell?" Let them run `example-4`: the 10 is lost and the cell ends at 6.
- **Checking the wrong number for zero.** The product uses the row of the second matrix that matches the first number's column, not the answer's row. Let them run `edge-skip-by-wrong-row`.
- **Taking the answer's width from the first matrix.** The columns come from the second. Let them run `edge-rectangular-tall`.
- **Keeping the numbers without their columns.** Ask which column of the answer a product goes to. Let them run `example-1`: the 5 is first in its list, so 15 lands in column 0 instead of column 1.

## Prerequisites

- Matrix multiplication: a cell is a row times a column.
- Nested loops over the rows and columns of a grid.
- A list of lists, with a pair in each place.
