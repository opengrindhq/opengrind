## Pattern

Multiply grids where most values are zero, and do work only where it can change the answer.

## Key insight

A product with a zero factor adds nothing. Remembering where the nonzero values are, once, lets the work follow only the useful products.

## Questions that lead there

1. In a row times a column, which products can you skip without changing the answer?
2. On a large sparse input, what fraction of the triple loop's multiplications are by zero?
3. How could you list the useful entries of each matrix ahead of time?
4. When a product lands in an answer cell, should the answer be replaced or added to?
5. What shape should the answer have, and where does that come from?

## Traps

- **Answer shaped by the first matrix.** The columns come from the second matrix. Let them run `edge-rectangular-tall`.
- **Checking the wrong entry before skipping.** The guard must look at the entry the product uses. Let them run `edge-skip-by-wrong-row`.
- **Overwriting instead of adding.** A cell gets one product from each shared index, and all of them count. Let them run `edge-diagonal-times-full`.
- **Assuming the widths match.** The inner sizes must agree, but the outer sizes can differ. Let them run `edge-rectangular-wide`.

## Prerequisites

- Matrix multiplication: each cell is a row times a column.
- Nested loops over rows and columns of a two-dimensional array.
- Storing a list of entries with their positions.
