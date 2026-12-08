## Try every rectangle

A rectangle is set by its top and bottom rows and its left and right columns. Fix all four edges, add up the cells inside, and keep the largest total that is no more than `k`.

This is correct. A `100 × 100` grid has about 25 million rectangles, and a big one can hold 10,000 cells to add up. Adding each rectangle's cells from scratch makes this O(m³n³) time, far too slow for the largest grids.

## Fix two rows, then search the columns

Fix the top and bottom rows. Each column now has one total: the sum of its cells between those two rows. The problem is reduced to a single row: find a run of consecutive column totals whose sum is as large as possible but not above `k`.

For a run from column `i + 1` to column `j`, its total is `P[j] - P[i]`, where `P` holds the running totals. For each new running total `P[j]`, you want the earlier `P[i]` that is as small as possible while still at least `P[j] - k`. Keep the earlier running totals in sorted order. A lookup then finds that value in logarithmic time.

Walk through example 1, `matrix = [[2, -1], [-3, 4]]`, `k = 3`, fixing the top row at 0 and the bottom row at 1. The column totals are `[-1, 3]`. Start with the running total 0 in the sorted list.

| Column | Column total | Running total | Earlier total at least running − 3 | Best |
|---|---|---|---|---|
| 0 | -1 | -1 | 0 gives -1 − 0 = -1 | -1 |
| 1 | 3 | 2 | -1 gives 2 − (-1) = 3 | 3 |

The best run is 3, the right-hand column. The answer is 3.

Cost: O(m²) row pairs, and for each one O(n log n) work on the sorted running totals, so O(m²·n·log n) time. O(n) space.
