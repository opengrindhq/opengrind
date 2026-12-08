## Pattern

Sliding 2D convolution or window pooling over a matrix using nested loops.

## Key insight

Because the kernel size is fixed at `3 x 3`, every output element can be computed in constant time by iterating through 9 offsets: `(dr, dc)` with `dr` and `dc` each 0, 1 or 2. The full matrix requires O(n^2) time, which matches the size of the output.

## Questions that lead there

1. How many `3 x 3` submatrices can fit inside an `n x n` matrix?
2. Which cells of the original grid contribute to the output at row `r` and column `c`?
3. Since each window contains exactly 9 elements, does computing each cell's maximum depend on `n`?

## Traps

- **Ignoring corner cells.** Checking only the center and cross-shaped orthogonal neighbors misses large values in the corners; test with `corner-max-trap`.
- **Using an incorrect window size.** Checking a `2 x 2` block instead of `3 x 3` misses maximum values located in the third row or column; test with `third-row-max-trap`.

## Prerequisites

- 2D array traversal and indexing.
- Nested loops and boundary checks.
