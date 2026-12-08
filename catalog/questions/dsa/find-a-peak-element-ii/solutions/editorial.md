## Global grid maximum

The largest element in the entire matrix has no neighbor strictly greater than itself. Because no two adjacent cells share the same value, this global maximum is always a valid peak. Scanning all `m * n` entries takes O(m * n) time and O(1) space. At `m, n <= 500`, this takes 250,000 operations, which easily passes standard execution limits, but does not satisfy the required `O(m log n)` bound.

## Binary search on columns

We can divide the search space by bisecting columns:
1. Choose the middle column `mid = (low + high) // 2`.
2. Find the row `best_r` containing the maximum value in column `mid`.
3. Because `mat[best_r][mid]` is the maximum in its column, it is strictly greater than both its top and bottom neighbors.
4. Compare `mat[best_r][mid]` to its left neighbor `mat[best_r][mid - 1]` and right neighbor `mat[best_r][mid + 1]`.
   - If it is strictly greater than both horizontal neighbors, `[best_r, mid]` is a peak.
   - If the left neighbor is strictly greater, there must be a peak in the left half `[low, mid - 1]`. The peak path cannot escape back across column `mid` because every entry in column `mid` is smaller than the left neighbor.
   - Otherwise, the right neighbor is strictly greater, so search the right half `[mid + 1, high]`.

Consider `mat = [[1, 3, 2], [4, 6, 5], [7, 9, 8]]`:

| Step | Search range | Middle column | Column entries | Column max row & value | Left / Right | Decision |
|---|---|---|---|---|---|---|
| 1 | Columns 0..2 | 1 | [3, 6, 9] | Row 2 (value 9) | 7 / 8 | 9 > 7 and 9 > 8: Peak at [2, 1] |

Finding the maximum of a column takes O(m) time. Bisecting `n` columns takes O(log n) steps, yielding O(m log n) time and O(1) space.
