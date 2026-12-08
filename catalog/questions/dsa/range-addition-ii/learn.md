## Pattern

Origin-anchored interval intersection: find the common overlap across all operations by independently tracking the minimum upper bound along each dimension.

## Key insight

Every operation increments a rectangle starting at `(0, 0)`. Therefore, cell `(0, 0)` receives every increment and always reaches the maximum value. Any other cell reaches this same maximum if and only if it falls inside every operation, which means its row is less than the minimum row bound and its column is less than the minimum column bound.

## Questions that lead there

1. Can any cell receive more increments than `(0, 0)`?
2. What is the value at `(0, 0)` after all operations finish?
3. Which other cells receive all of those increments?
4. If one rectangle has bounds `(a_1, b_1)` and another has bounds `(a_2, b_2)`, what is their overlap?
5. How does this extend to all rectangles in `ops`?
6. What happens if `ops` contains no operations?

## Traps

- **Independent dimensions.** Choosing the operation with the smallest area a * b instead of minimizing a and b independently fails on `independent-min-coords`.
- **Empty operations.** Attempting to read ops[0] or taking min() over an empty list crashes on `empty-ops`.
- **Full coverage.** Assuming operations must be smaller than the grid fails on `value-limits-full-matrix-ops` and `full-coverage-op`.

## Prerequisites

- Matrix indexing.
- Finding the minimum value in an array.
